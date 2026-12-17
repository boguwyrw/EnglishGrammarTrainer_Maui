using EnglishGrammarTrainer.Models;

namespace EnglishGrammarTrainer.Services;

public class ExerciseSessionService
{
    private readonly ExerciseQuestionService _questionService;
    private readonly AnswerValidationService _validationService;

    private readonly object _sync = new();
    private readonly SemaphoreSlim _lifecycleLock = new(1, 1);

    private List<ExerciseQuestion> _questions = new();
    private ExerciseResult? _result;

    private int _totalQuestions;
    private int _currentQuestionIndex;
    private DateTime _questionStartedAt;

    private bool _isSessionActive;
    private bool _isCurrentQuestionAnswered;
    private bool _isGeneratingQuestions;

    private string? _generationError;

    private CancellationTokenSource? _generationCts;
    private Task? _backgroundGenerationTask;

    private const int MaxAttemptsWithoutProgress = 3;

    public event EventHandler? GenerationStateChanged;

    public ExerciseSessionService(
        ExerciseQuestionService questionService,
        AnswerValidationService validationService)
    {
        _questionService = questionService;
        _validationService = validationService;
    }

    public int CurrentQuestionNumber
    {
        get
        {
            lock (_sync)
                return _isSessionActive
                    ? _currentQuestionIndex + 1
                    : 0;
        }
    }

    public int TotalQuestions
    {
        get
        {
            lock (_sync)
                return _totalQuestions;
        }
    }

    public int GeneratedQuestions
    {
        get
        {
            lock (_sync)
                return _questions.Count;
        }
    }

    public int CorrectAnswers
    {
        get
        {
            lock (_sync)
                return _result?.CorrectAnswers ?? 0;
        }
    }

    public int AnsweredQuestions
    {
        get
        {
            lock (_sync)
                return _result?.Answers.Count ?? 0;
        }
    }

    public bool IsSessionActive
    {
        get
        {
            lock (_sync)
                return _isSessionActive;
        }
    }

    public bool IsCurrentQuestionAnswered
    {
        get
        {
            lock (_sync)
                return _isCurrentQuestionAnswered;
        }
    }

    public bool IsGeneratingQuestions
    {
        get
        {
            lock (_sync)
                return _isGeneratingQuestions;
        }
    }

    public string? GenerationError
    {
        get
        {
            lock (_sync)
                return _generationError;
        }
    }

    public bool IsLastQuestion
    {
        get
        {
            lock (_sync)
            {
                return _isSessionActive &&
                    _currentQuestionIndex == _totalQuestions - 1;
            }
        }
    }

    public bool IsNextQuestionAvailable
    {
        get
        {
            lock (_sync)
            {
                return _isSessionActive &&
                    _currentQuestionIndex + 1 < _questions.Count;
            }
        }
    }

    public ExerciseQuestion? CurrentQuestion
    {
        get
        {
            lock (_sync)
            {
                if (!_isSessionActive ||
                    _currentQuestionIndex >= _questions.Count)
                {
                    return null;
                }

                return _questions[_currentQuestionIndex];
            }
        }
    }

    // ASYNCHRONOUS SESSION

    public async Task StartSessionAsync(
        ExerciseSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (settings.QuestionCount is not (5 or 10 or 15 or 20))
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings.QuestionCount));
        }

        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            await StopGenerationAsync();

            var sessionSettings = CopySettings(settings);

            var cts = CancellationTokenSource
                .CreateLinkedTokenSource(cancellationToken);

            lock (_sync)
            {
                _generationCts = cts;
                _questions = new List<ExerciseQuestion>();
                _result = null;

                _totalQuestions = sessionSettings.QuestionCount;
                _currentQuestionIndex = 0;

                _isSessionActive = false;
                _isCurrentQuestionAnswered = false;
                _isGeneratingQuestions = true;

                _generationError = null;
            }

            try
            {
                await GenerateUntilAsync(
                    sessionSettings,
                    ExerciseQuestionService.BatchSize,
                    cts.Token);

                cts.Token.ThrowIfCancellationRequested();

                lock (_sync)
                {
                    cts.Token.ThrowIfCancellationRequested();

                    _result = new ExerciseResult
                    {
                        Settings = sessionSettings,
                        StartedAt = DateTime.UtcNow
                    };

                    _questionStartedAt = DateTime.UtcNow;
                    _isSessionActive = true;
                    _isGeneratingQuestions = false;

                    if (_questions.Count < _totalQuestions)
                    {
                        StartBackgroundGenerationLocked(
                            sessionSettings,
                            cts.Token);
                    }
                }
            }
            catch
            {
                await StopGenerationAsync();
                throw;
            }
        }
        finally
        {
            _lifecycleLock.Release();
            NotifyGenerationStateChanged();
        }
    }

    // SYNCHRONOUS SESSION

    public void StartSession(ExerciseSettings settings)
    {
        if (settings.QuestionCount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings.QuestionCount));
        }

        if (!_lifecycleLock.Wait(0))
        {
            throw new InvalidOperationException(
                "Another session operation is in progress.");
        }

        try
        {
            lock (_sync)
            {
                if (_isGeneratingQuestions ||
                    _backgroundGenerationTask is
                    { IsCompleted: false })
                {
                    throw new InvalidOperationException(
                        "Question generation is in progress.");
                }

                _generationCts?.Dispose();
                _generationCts = null;
                _backgroundGenerationTask = null;

                var sessionSettings = CopySettings(settings);

                var questions =
                    _questionService.GetQuestions(sessionSettings);

                if (questions.Count == 0)
                {
                    throw new InvalidOperationException(
                        "No questions available.");
                }

                sessionSettings.QuestionCount = questions.Count;

                _questions = questions;
                _totalQuestions = questions.Count;

                _result = new ExerciseResult
                {
                    Settings = sessionSettings,
                    StartedAt = DateTime.UtcNow
                };

                _currentQuestionIndex = 0;
                _questionStartedAt = DateTime.UtcNow;

                _isCurrentQuestionAnswered = false;
                _isGeneratingQuestions = false;
                _generationError = null;
                _isSessionActive = true;
            }
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    // QUESTION GENERATION

    private async Task GenerateUntilAsync(
        ExerciseSettings settings,
        int targetCount,
        CancellationToken cancellationToken)
    {
        int attemptsWithoutProgress = 0;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_sync)
            {
                if (_questions.Count >= targetCount)
                    return;
            }

            var batch =
                await _questionService.GetQuestionBatchAsync(
                    settings,
                    cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            if (batch.Count != ExerciseQuestionService.BatchSize)
            {
                throw new InvalidOperationException(
                    "Incorrect number of generated questions.");
            }

            int addedQuestions = 0;

            lock (_sync)
            {
                cancellationToken.ThrowIfCancellationRequested();

                foreach (var question in batch)
                {
                    if (_questions.Count >= targetCount)
                        break;

                    if (IsDuplicateQuestion(question))
                        continue;

                    _questions.Add(question);
                    addedQuestions++;
                }
            }

            if (addedQuestions == 0)
            {
                attemptsWithoutProgress++;

                if (attemptsWithoutProgress >=
                    MaxAttemptsWithoutProgress)
                {
                    throw new InvalidOperationException(
                        "Unable to generate enough unique questions.");
                }
            }
            else
            {
                attemptsWithoutProgress = 0;
            }

            NotifyGenerationStateChanged();
        }
    }

    private void StartBackgroundGenerationLocked(
        ExerciseSettings settings,
        CancellationToken cancellationToken)
    {
        _isGeneratingQuestions = true;
        _generationError = null;

        _backgroundGenerationTask = Task.Run(
            () => GenerateRemainingQuestionsAsync(
                settings,
                cancellationToken));
    }

    private async Task GenerateRemainingQuestionsAsync(
        ExerciseSettings settings,
        CancellationToken cancellationToken)
    {
        try
        {
            await GenerateUntilAsync(
                settings,
                settings.QuestionCount,
                cancellationToken);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Generation cancelled.
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            lock (_sync)
            {
                _generationError =
                    "Unable to generate the remaining questions. " +
                    "Please try again.";
            }
        }
        finally
        {
            lock (_sync)
            {
                _isGeneratingQuestions = false;
            }

            NotifyGenerationStateChanged();
        }
    }

    // DUPLICATE VALIDATION

    private bool IsDuplicateQuestion(ExerciseQuestion question)
    {
        return _questions.Any(existing =>
            existing.Tense == question.Tense &&
            existing.Type == question.Type &&
            string.Equals(
                NormalizeQuestion(existing.Question),
                NormalizeQuestion(question.Question),
                StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizeQuestion(string question)
    {
        return string.Join(
            " ",
            question.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));
    }

    // RETRY GENERATION

    public bool RetryGeneration()
    {
        lock (_sync)
        {
            if (!_isSessionActive || _result is null)
                return false;

            if (_isGeneratingQuestions)
                return false;

            if (_questions.Count >= _totalQuestions)
                return false;

            if (_generationCts is null ||
                _generationCts.IsCancellationRequested)
            {
                return false;
            }

            if (_backgroundGenerationTask is
                { IsCompleted: false })
            {
                return false;
            }

            StartBackgroundGenerationLocked(
                _result.Settings,
                _generationCts.Token);
        }

        NotifyGenerationStateChanged();

        return true;
    }

    // ANSWER VALIDATION

    public ExerciseAnswer SubmitAnswer(string userAnswer)
    {
        lock (_sync)
        {
            if (!_isSessionActive || _result is null)
            {
                throw new InvalidOperationException(
                    "No active exercise session.");
            }

            if (_isCurrentQuestionAnswered)
            {
                throw new InvalidOperationException(
                    "The question has already been answered.");
            }

            if (string.IsNullOrWhiteSpace(userAnswer))
            {
                throw new ArgumentException(
                    "The answer cannot be empty.",
                    nameof(userAnswer));
            }

            var question = _questions[_currentQuestionIndex];

            var answer = new ExerciseAnswer
            {
                Question = question,
                UserAnswer = userAnswer,

                IsCorrect = _validationService.ValidateAnswer(
                    question,
                    userAnswer),

                TimeSpent =
                    DateTime.UtcNow - _questionStartedAt
            };

            _result.Answers.Add(answer);
            _isCurrentQuestionAnswered = true;

            if (_currentQuestionIndex == _totalQuestions - 1)
                _result.CompletedAt = DateTime.UtcNow;

            return answer;
        }
    }

    // NEXT QUESTION

    public bool MoveToNextQuestion()
    {
        lock (_sync)
        {
            if (!_isSessionActive ||
                !_isCurrentQuestionAnswered)
            {
                return false;
            }

            if (_currentQuestionIndex >= _totalQuestions - 1)
                return false;

            if (_currentQuestionIndex + 1 >= _questions.Count)
                return false;

            _currentQuestionIndex++;
            _isCurrentQuestionAnswered = false;
            _questionStartedAt = DateTime.UtcNow;

            return true;
        }
    }

    // COMPLETE SESSION

    public ExerciseResult CompleteSession()
    {
        ExerciseResult result;

        lock (_sync)
        {
            if (!_isSessionActive || _result is null)
            {
                throw new InvalidOperationException(
                    "No active exercise session.");
            }

            if (_result.Answers.Count != _totalQuestions)
            {
                throw new InvalidOperationException(
                    "Not all questions have been answered.");
            }

            _isSessionActive = false;

            result = _result;
        }

        return result;
    }

    // CANCEL SESSION

    public async Task CancelSessionAsync()
    {
        CancellationTokenSource? cts;

        lock (_sync)
        {
            _isSessionActive = false;
            cts = _generationCts;
        }

        CancelSafely(cts);

        await _lifecycleLock.WaitAsync();

        try
        {
            await StopGenerationAsync();
        }
        finally
        {
            _lifecycleLock.Release();
            NotifyGenerationStateChanged();
        }
    }

    private async Task StopGenerationAsync()
    {
        CancellationTokenSource? cts;
        Task? generationTask;

        lock (_sync)
        {
            _isSessionActive = false;

            cts = _generationCts;
            generationTask = _backgroundGenerationTask;
        }

        CancelSafely(cts);

        try
        {
            if (generationTask is not null)
                await generationTask;
        }
        finally
        {
            lock (_sync)
            {
                _generationCts = null;
                _backgroundGenerationTask = null;

                _isGeneratingQuestions = false;
                _generationError = null;
            }

            cts?.Dispose();
        }
    }

    private static void CancelSafely(
        CancellationTokenSource? cts)
    {
        try
        {
            cts?.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // Cancellation source already disposed.
        }
    }

    // HELPERS

    private static ExerciseSettings CopySettings(
        ExerciseSettings settings)
    {
        return new ExerciseSettings
        {
            Tense = settings.Tense,
            Type = settings.Type,
            QuestionCount = settings.QuestionCount
        };
    }

    private void NotifyGenerationStateChanged()
    {
        GenerationStateChanged?.Invoke(
            this,
            EventArgs.Empty);
    }
}