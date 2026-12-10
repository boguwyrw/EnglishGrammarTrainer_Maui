using EnglishGrammarTrainer.Models;

namespace EnglishGrammarTrainer.Services;

public class ExerciseSessionService
{
    private readonly ExerciseQuestionService _questionService;
    private readonly AnswerValidationService _validationService;

    private List<ExerciseQuestion> _questions = new();
    private ExerciseResult? _result;
    private int _currentQuestionIndex;
    private DateTime _questionStartedAt;
    private bool _isCurrentQuestionAnswered;

    public ExerciseSessionService(
        ExerciseQuestionService questionService,
        AnswerValidationService validationService)
    {
        _questionService = questionService;
        _validationService = validationService;
    }

    public int CurrentQuestionNumber =>
        IsSessionActive ? _currentQuestionIndex + 1 : 0;

    public int TotalQuestions => _questions.Count;

    public int CorrectAnswers =>
        _result?.CorrectAnswers ?? 0;

    public int AnsweredQuestions =>
        _result?.Answers.Count ?? 0;

    public bool IsSessionActive { get; private set; }

    public bool IsCurrentQuestionAnswered =>
        _isCurrentQuestionAnswered;

    public bool IsLastQuestion =>
        IsSessionActive &&
        _currentQuestionIndex == _questions.Count - 1;

    public ExerciseQuestion? CurrentQuestion =>
        IsSessionActive
            ? _questions[_currentQuestionIndex]
            : null;

    public async Task StartSessionAsync(
    ExerciseSettings settings,
    CancellationToken cancellationToken = default)
    {
        if (settings.QuestionCount is not (5 or 10 or 15 or 20))
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings.QuestionCount));
        }

        var sessionSettings = new ExerciseSettings
        {
            Tense = settings.Tense,
            Type = settings.Type,
            QuestionCount = settings.QuestionCount
        };

        var questions = await _questionService.GetQuestionsAsync(
            sessionSettings,
            cancellationToken);

        if (questions.Count != sessionSettings.QuestionCount)
        {
            throw new InvalidOperationException(
                "Incorrect number of generated questions.");
        }

        _questions = questions;

        _result = new ExerciseResult
        {
            Settings = sessionSettings,
            StartedAt = DateTime.UtcNow
        };

        _currentQuestionIndex = 0;
        _isCurrentQuestionAnswered = false;
        _questionStartedAt = DateTime.UtcNow;

        IsSessionActive = true;
    }

    public void StartSession(ExerciseSettings settings)
    {
        if (settings.QuestionCount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(settings.QuestionCount));

        var sessionSettings = new ExerciseSettings
        {
            Tense = settings.Tense,
            Type = settings.Type,
            QuestionCount = settings.QuestionCount
        };

        var questions =
            _questionService.GetQuestions(sessionSettings);

        if (questions.Count == 0)
            throw new InvalidOperationException(
                "No questions available.");

        _questions = questions;

        _result = new ExerciseResult
        {
            Settings = sessionSettings,
            StartedAt = DateTime.UtcNow
        };

        _currentQuestionIndex = 0;
        _isCurrentQuestionAnswered = false;
        _questionStartedAt = DateTime.UtcNow;

        IsSessionActive = true;
    }

    public ExerciseAnswer SubmitAnswer(string userAnswer)
    {
        if (!IsSessionActive || _result is null)
            throw new InvalidOperationException(
                "No active exercise session.");

        if (_isCurrentQuestionAnswered)
            throw new InvalidOperationException(
                "The question has already been answered.");

        if (string.IsNullOrWhiteSpace(userAnswer))
            throw new ArgumentException(
                "The answer cannot be empty.",
                nameof(userAnswer));

        var question = _questions[_currentQuestionIndex];

        var answer = new ExerciseAnswer
        {
            Question = question,
            UserAnswer = userAnswer,
            IsCorrect = _validationService.ValidateAnswer(
                question, userAnswer),
            TimeSpent = DateTime.UtcNow - _questionStartedAt
        };

        _result.Answers.Add(answer);
        _isCurrentQuestionAnswered = true;

        if (IsLastQuestion)
            _result.CompletedAt = DateTime.UtcNow;

        return answer;
    }

    public bool MoveToNextQuestion()
    {
        if (!IsSessionActive || !_isCurrentQuestionAnswered)
            return false;

        if (IsLastQuestion)
            return false;

        _currentQuestionIndex++;
        _isCurrentQuestionAnswered = false;
        _questionStartedAt = DateTime.UtcNow;

        return true;
    }

    public ExerciseResult CompleteSession()
    {
        if (!IsSessionActive || _result is null)
            throw new InvalidOperationException(
                "No active exercise session.");

        if (AnsweredQuestions != TotalQuestions)
            throw new InvalidOperationException(
                "Not all questions have been answered.");

        IsSessionActive = false;

        return _result;
    }
}