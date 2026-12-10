using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnglishGrammarTrainer.Models;
using EnglishGrammarTrainer.Services;
using EnglishGrammarTrainer.Views;
using System.Collections.ObjectModel;

namespace EnglishGrammarTrainer.ViewModels;

public partial class ExerciseViewModel
    : ObservableObject, IQueryAttributable
{
    private readonly ExerciseSessionService _sessionService;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public bool HasError =>
        !string.IsNullOrWhiteSpace(ErrorMessage);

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

    public bool CanEditAnswer => !IsAnswerChecked;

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
        IsLastQuestion ? "Show results" : "Next question";

    public async void ApplyQueryAttributes(
    IDictionary<string, object> query)
    {
        if (query.TryGetValue("Settings", out var value)
            && value is ExerciseSettings settings)
        {
            await StartSessionAsync(settings);
        }
    }

    private async Task StartSessionAsync(
    ExerciseSettings settings)
    {
        if (IsLoading)
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            SelectedTense = settings.Tense;

            TotalQuestions = 0;
            CorrectAnswers = 0;
            Progress = 0;
            SessionResult = null;

            CurrentQuestion = null;
            CurrentQuestionNumber = 0;
            UserAnswer = string.Empty;
            Options.Clear();

            IsAnswerChecked = false;
            IsCorrect = false;
            IsLastQuestion = false;

            await _sessionService.StartSessionAsync(settings);

            TotalQuestions = _sessionService.TotalQuestions;

            LoadCurrentQuestion();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;

            CheckAnswerCommand.NotifyCanExecuteChanged();
            NextQuestionCommand.NotifyCanExecuteChanged();
        }
    }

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
        NextQuestionCommand.NotifyCanExecuteChanged();
    }

    private void UpdateProgress()
    {
        Progress = TotalQuestions == 0
            ? 0
            : (double)_sessionService.AnsweredQuestions
                / TotalQuestions;
    }

    [RelayCommand]
    private void SelectAnswer(string answer)
    {
        if (!IsAnswerChecked)
            UserAnswer = answer;
    }

    private bool CanCheckAnswer()
    {
        return !IsLoading
            && !HasError
            && _sessionService.IsSessionActive
            && CurrentQuestion is not null
            && !IsAnswerChecked
            && !string.IsNullOrWhiteSpace(UserAnswer);
    }

    [RelayCommand(CanExecute = nameof(CanCheckAnswer))]
    private void CheckAnswer()
    {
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
    }

    private bool CanMoveNext()
    {
        return !IsLoading
            && !HasError
            && IsAnswerChecked
            && (_sessionService.IsSessionActive
                || SessionResult is not null);
    }

    [RelayCommand(CanExecute = nameof(CanMoveNext))]
    private async Task NextQuestionAsync()
    {
        if (IsLastQuestion)
        {
            SessionResult ??=
                _sessionService.CompleteSession();

            await Shell.Current.GoToAsync(
                nameof(ExerciseResultPage),
                new ShellNavigationQueryParameters
                {
                    ["Result"] = SessionResult
                });

            return;
        }

        if (_sessionService.MoveToNextQuestion())
            LoadCurrentQuestion();
    }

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

        CheckAnswerCommand.NotifyCanExecuteChanged();
    }

    partial void OnUserAnswerChanged(string value)
    {
        CheckAnswerCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsAnswerCheckedChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditAnswer));
        OnPropertyChanged(nameof(ShowCorrectAnswer));

        CheckAnswerCommand.NotifyCanExecuteChanged();
        NextQuestionCommand.NotifyCanExecuteChanged();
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
        OnPropertyChanged(nameof(NextButtonText));
    }

    partial void OnIsLoadingChanged(bool value)
    {
        CheckAnswerCommand.NotifyCanExecuteChanged();
        NextQuestionCommand.NotifyCanExecuteChanged();
    }

    partial void OnErrorMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasError));
    }
}