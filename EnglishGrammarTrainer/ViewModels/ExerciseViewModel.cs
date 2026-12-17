using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnglishGrammarTrainer.Models;
using EnglishGrammarTrainer.Services;
using EnglishGrammarTrainer.Views;
using Microsoft.Maui.ApplicationModel;
using System.Collections.ObjectModel;

namespace EnglishGrammarTrainer.ViewModels;

public partial class ExerciseViewModel
    : ObservableObject, IQueryAttributable
{
    private readonly ExerciseSessionService _sessionService;

    private CancellationTokenSource? _sessionCts;
    private ExerciseSettings? _sessionSettings;
    private bool _isSubscribed;
    private bool _isLeaving;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isGeneratingQuestions;

    [ObservableProperty]
    private int generatedQuestions;

    [ObservableProperty]
    private string generationError = string.Empty;

    [ObservableProperty]
    private bool isNextQuestionAvailable;

    [ObservableProperty]
    private GrammarTense selectedTense;

    [ObservableProperty]
    private ExerciseQuestion? currentQuestion;

    [ObservableProperty]
    private string userAnswer = string.Empty;

    [ObservableProperty]
    private ObservableCollection<string> options = new();

    [ObservableProperty]
    private int currentQuestionNumber;

    [ObservableProperty]
    private int totalQuestions;

    [ObservableProperty]
    private int correctAnswers;

    [ObservableProperty]
    private double progress;

    [ObservableProperty]
    private bool isAnswerChecked;

    [ObservableProperty]
    private bool isCorrect;

    [ObservableProperty]
    private bool isLastQuestion;

    [ObservableProperty]
    private string correctAnswer = string.Empty;

    [ObservableProperty]
    private string explanation = string.Empty;

    [ObservableProperty]
    private ExerciseResult? sessionResult;

    public ExerciseViewModel(
        ExerciseSessionService sessionService)
    {
        _sessionService = sessionService;
    }

    // GENERATION STATE

    public bool HasError =>
        !string.IsNullOrWhiteSpace(ErrorMessage);

    public bool HasGenerationError =>
        !string.IsNullOrWhiteSpace(GenerationError);

    public bool IsWaitingForNextQuestion =>
        !IsLoading &&
        IsAnswerChecked &&
        !IsLastQuestion &&
        !IsNextQuestionAvailable &&
        IsGeneratingQuestions;

    public string GenerationStatus =>
        $"Generated questions: {GeneratedQuestions}/{TotalQuestions}";

    // APPEARANCE

    public string TenseTitle => SelectedTense switch
    {
        GrammarTense.PresentSimple => "Present Simple",
        GrammarTense.PastSimple => "Past Simple",
        GrammarTense.Mixed => "Mixed Practice",
        _ => string.Empty
    };

    public Color AccentColor => SelectedTense switch
    {
        GrammarTense.PresentSimple => Color.FromArgb("#2563EB"),
        GrammarTense.PastSimple => Color.FromArgb("#16865C"),
        GrammarTense.Mixed => Color.FromArgb("#D97706"),
        _ => Color.FromArgb("#64748B")
    };

    public Color CorrectColor => SelectedTense switch
    {
        GrammarTense.PresentSimple => Color.FromArgb("#0891B2"),
        GrammarTense.PastSimple => Color.FromArgb("#20B34E"),
        GrammarTense.Mixed => Color.FromArgb("#3D8257"),
        _ => Color.FromArgb("#16A34A")
    };

    public Color IncorrectColor => SelectedTense switch
    {
        GrammarTense.PresentSimple => Color.FromArgb("#DC2626"),
        GrammarTense.PastSimple => Color.FromArgb("#A62828"),
        GrammarTense.Mixed => Color.FromArgb("#995353"),
        _ => Color.FromArgb("#DC2626")
    };

    public Color CorrectBackgroundColor => SelectedTense switch
    {
        GrammarTense.PresentSimple => Color.FromArgb("#CFFAFE"),
        GrammarTense.PastSimple => Color.FromArgb("#E3F5E9"),
        GrammarTense.Mixed => Color.FromArgb("#DCFCE7"),
        _ => Color.FromArgb("#DCFCE7")
    };

    public Color IncorrectBackgroundColor =>
        Color.FromArgb("#FEF2F2");

    public string ExerciseTypeTitle =>
        CurrentQuestion?.Type switch
        {
            ExerciseType.MultipleChoice =>
                "Multiple Choice",

            ExerciseType.FillInTheBlanks =>
                "Fill in the Blanks",

            ExerciseType.SentenceTransformation =>
                "Sentence Transformation",

            ExerciseType.Translation =>
                "Translation",

            _ => string.Empty
        };

    public bool IsMultipleChoice =>
        CurrentQuestion?.Type == ExerciseType.MultipleChoice;

    public bool IsTextAnswer =>
        CurrentQuestion is not null && !IsMultipleChoice;

    public bool CanEditAnswer =>
        !_isLeaving &&
        !IsLoading &&
        CurrentQuestion is not null &&
        !IsAnswerChecked;

    public bool ShowCorrectAnswer =>
        IsAnswerChecked && !IsCorrect;

    public string FeedbackTitle =>
        IsCorrect ? "Correct answer!" : "Incorrect answer";

    public Color FeedbackColor =>
        IsCorrect ? CorrectColor : IncorrectColor;

    public Color FeedbackBackgroundColor =>
        IsCorrect
            ? CorrectBackgroundColor
            : IncorrectBackgroundColor;

    public string NextButtonText =>
        IsLastQuestion
            ? "Show results"
            : IsWaitingForNextQuestion
                ? "Generating next questions..."
                : "Next question";

    // NAVIGATION

    public async void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Settings", out var value)
            && value is ExerciseSettings settings)
        {
            await StartSessionAsync(settings);
        }
    }

    // SESSION INITIALIZATION

    private async Task StartSessionAsync(
        ExerciseSettings settings)
    {
        if (IsLoading || _isLeaving)
            return;

        _sessionSettings = new ExerciseSettings
        {
            Tense = settings.Tense,
            Type = settings.Type,
            QuestionCount = settings.QuestionCount
        };

        _sessionCts?.Cancel();
        _sessionCts?.Dispose();

        var cts = new CancellationTokenSource();
        _sessionCts = cts;

        SubscribeToGenerationEvents();

        IsLoading = true;

        try
        {
            ErrorMessage = string.Empty;
            GenerationError = string.Empty;

            SelectedTense = settings.Tense;

            TotalQuestions = settings.QuestionCount;
            GeneratedQuestions = 0;
            CorrectAnswers = 0;
            Progress = 0;

            SessionResult = null;
            CurrentQuestion = null;
            CurrentQuestionNumber = 0;

            UserAnswer = string.Empty;
            CorrectAnswer = string.Empty;
            Explanation = string.Empty;

            Options.Clear();

            IsAnswerChecked = false;
            IsCorrect = false;
            IsLastQuestion = false;

            IsNextQuestionAvailable = false;
            IsGeneratingQuestions = false;

            await _sessionService.StartSessionAsync(
                _sessionSettings,
                cts.Token);

            cts.Token.ThrowIfCancellationRequested();

            if (_isLeaving)
                return;

            TotalQuestions = _sessionService.TotalQuestions;

            LoadCurrentQuestion();
            RefreshGenerationState();
        }
        catch (OperationCanceledException)
            when (cts.IsCancellationRequested)
        {
            // Session cancelled.
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            if (!_isLeaving)
            {
                ErrorMessage =
                    "Unable to generate questions. " +
                    "Please try again.";
            }
        }
        finally
        {
            IsLoading = false;

            if (!_isLeaving)
                RefreshGenerationState();

            RefreshCommands();
        }
    }

    // GENERATION EVENTS

    private void SubscribeToGenerationEvents()
    {
        if (_isSubscribed)
            return;

        _sessionService.GenerationStateChanged +=
            OnGenerationStateChanged;

        _isSubscribed = true;
    }

    private void UnsubscribeFromGenerationEvents()
    {
        if (!_isSubscribed)
            return;

        _sessionService.GenerationStateChanged -=
            OnGenerationStateChanged;

        _isSubscribed = false;
    }

    private void OnGenerationStateChanged(
        object? sender,
        EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (!_isSubscribed || _isLeaving)
                return;

            RefreshGenerationState();
        });
    }

    private void RefreshGenerationState()
    {
        GeneratedQuestions =
            _sessionService.GeneratedQuestions;

        IsGeneratingQuestions =
            _sessionService.IsGeneratingQuestions;

        GenerationError =
            _sessionService.GenerationError ?? string.Empty;

        IsNextQuestionAvailable =
            _sessionService.IsNextQuestionAvailable;

        RefreshCommands();
    }

    // LOAD QUESTION

    private void LoadCurrentQuestion()
    {
        CurrentQuestion = _sessionService.CurrentQuestion;

        CurrentQuestionNumber =
            _sessionService.CurrentQuestionNumber;

        IsLastQuestion = _sessionService.IsLastQuestion;

        Options = new ObservableCollection<string>(
            CurrentQuestion?.Options ?? new List<string>());

        UserAnswer = string.Empty;
        CorrectAnswer = string.Empty;
        Explanation = string.Empty;

        IsCorrect = false;
        IsAnswerChecked = false;

        UpdateProgress();
        RefreshGenerationState();
    }

    private void UpdateProgress()
    {
        Progress = TotalQuestions == 0
            ? 0
            : (double)_sessionService.AnsweredQuestions
                / TotalQuestions;
    }

    // SELECT ANSWER

    [RelayCommand]
    private void SelectAnswer(string answer)
    {
        if (CanEditAnswer)
            UserAnswer = answer;
    }

    // CHECK ANSWER

    private bool CanCheckAnswer()
    {
        return !_isLeaving
            && !IsLoading
            && !HasError
            && _sessionService.IsSessionActive
            && CurrentQuestion is not null
            && !IsAnswerChecked
            && !string.IsNullOrWhiteSpace(UserAnswer);
    }

    [RelayCommand(CanExecute = nameof(CanCheckAnswer))]
    private void CheckAnswer()
    {
        if (!CanCheckAnswer())
            return;

        var answer =
            _sessionService.SubmitAnswer(UserAnswer);

        IsCorrect = answer.IsCorrect;

        CorrectAnswer =
            answer.Question.CorrectAnswers.FirstOrDefault()
            ?? string.Empty;

        Explanation = answer.Question.Explanation;

        CorrectAnswers = _sessionService.CorrectAnswers;

        IsAnswerChecked = true;

        UpdateProgress();
        RefreshGenerationState();
    }

    // NEXT QUESTION

    private bool CanMoveNext()
    {
        if (_isLeaving ||
            IsLoading ||
            HasError ||
            !IsAnswerChecked)
        {
            return false;
        }

        if (IsLastQuestion)
        {
            return _sessionService.IsSessionActive
                || SessionResult is not null;
        }

        return _sessionService.IsSessionActive
            && IsNextQuestionAvailable;
    }

    [RelayCommand(CanExecute = nameof(CanMoveNext))]
    private async Task NextQuestionAsync()
    {
        if (!CanMoveNext())
            return;

        if (IsLastQuestion)
        {
            SessionResult ??=
                _sessionService.CompleteSession();

            try
            {
                await Shell.Current.GoToAsync(
                    nameof(ExerciseResultPage),
                    new ShellNavigationQueryParameters
                    {
                        ["Result"] = SessionResult
                    });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                await Shell.Current.DisplayAlert(
                    "Navigation error",
                    "Unable to open the results page.",
                    "OK");
            }

            return;
        }

        if (_sessionService.MoveToNextQuestion())
        {
            LoadCurrentQuestion();
        }
        else
        {
            RefreshGenerationState();
        }
    }

    // RETRY GENERATION

    private bool CanRetryGeneration()
    {
        if (_isLeaving || IsLoading)
            return false;

        if (HasError && _sessionSettings is not null)
            return true;

        return _sessionService.IsSessionActive
            && !IsGeneratingQuestions
            && HasGenerationError
            && GeneratedQuestions < TotalQuestions;
    }

    [RelayCommand(CanExecute = nameof(CanRetryGeneration))]
    private async Task RetryGenerationAsync()
    {
        if (!CanRetryGeneration())
            return;

        if (HasError && _sessionSettings is not null)
        {
            await StartSessionAsync(_sessionSettings);
            return;
        }

        _sessionService.RetryGeneration();

        RefreshGenerationState();
    }

    // CANCEL SESSION

    public async Task CancelSessionAsync()
    {
        if (_isLeaving)
            return;

        _isLeaving = true;

        RefreshCommands();

        UnsubscribeFromGenerationEvents();

        var cts = _sessionCts;

        try
        {
            cts?.Cancel();

            await _sessionService.CancelSessionAsync();
        }
        finally
        {
            cts?.Dispose();
            _sessionCts = null;

            IsLoading = false;
            IsGeneratingQuestions = false;
            IsNextQuestionAvailable = false;

            GenerationError = string.Empty;

            _isLeaving = false;

            RefreshCommands();
        }
    }

    // COMMAND STATE

    private void RefreshCommands()
    {
        CheckAnswerCommand.NotifyCanExecuteChanged();
        NextQuestionCommand.NotifyCanExecuteChanged();
        RetryGenerationCommand.NotifyCanExecuteChanged();

        OnPropertyChanged(nameof(CanEditAnswer));
    }

    private void RefreshWaitingState()
    {
        OnPropertyChanged(nameof(IsWaitingForNextQuestion));
        OnPropertyChanged(nameof(NextButtonText));

        RefreshCommands();
    }

    // PROPERTY CHANGES

    partial void OnSelectedTenseChanged(GrammarTense value)
    {
        OnPropertyChanged(nameof(TenseTitle));
        OnPropertyChanged(nameof(AccentColor));
        OnPropertyChanged(nameof(CorrectColor));
        OnPropertyChanged(nameof(IncorrectColor));
        OnPropertyChanged(nameof(CorrectBackgroundColor));
        OnPropertyChanged(nameof(FeedbackColor));
        OnPropertyChanged(nameof(FeedbackBackgroundColor));
    }

    partial void OnCurrentQuestionChanged(
        ExerciseQuestion? value)
    {
        OnPropertyChanged(nameof(ExerciseTypeTitle));
        OnPropertyChanged(nameof(IsMultipleChoice));
        OnPropertyChanged(nameof(IsTextAnswer));

        RefreshCommands();
    }

    partial void OnUserAnswerChanged(string value)
    {
        CheckAnswerCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsAnswerCheckedChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditAnswer));
        OnPropertyChanged(nameof(ShowCorrectAnswer));

        RefreshWaitingState();
    }

    partial void OnIsCorrectChanged(bool value)
    {
        OnPropertyChanged(nameof(FeedbackTitle));
        OnPropertyChanged(nameof(FeedbackColor));
        OnPropertyChanged(nameof(FeedbackBackgroundColor));
        OnPropertyChanged(nameof(ShowCorrectAnswer));
    }

    partial void OnIsLastQuestionChanged(bool value)
    {
        RefreshWaitingState();
    }

    partial void OnIsLoadingChanged(bool value)
    {
        RefreshWaitingState();
    }

    partial void OnErrorMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasError));

        RefreshCommands();
    }

    partial void OnGenerationErrorChanged(string value)
    {
        OnPropertyChanged(nameof(HasGenerationError));

        RefreshCommands();
    }

    partial void OnIsGeneratingQuestionsChanged(bool value)
    {
        RefreshWaitingState();
    }

    partial void OnIsNextQuestionAvailableChanged(bool value)
    {
        RefreshWaitingState();
    }

    partial void OnGeneratedQuestionsChanged(int value)
    {
        OnPropertyChanged(nameof(GenerationStatus));

        RefreshCommands();
    }

    partial void OnTotalQuestionsChanged(int value)
    {
        OnPropertyChanged(nameof(GenerationStatus));
    }
}