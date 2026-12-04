using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnglishGrammarTrainer.Models;
using EnglishGrammarTrainer.Views;

namespace EnglishGrammarTrainer.ViewModels;

public partial class ExerciseResultViewModel
    : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private ExerciseResult? result;

    public GrammarTense SelectedTense =>
        Result?.Settings.Tense
        ?? GrammarTense.PresentSimple;

    public string TenseTitle => SelectedTense switch
    {
        GrammarTense.PresentSimple => "Present Simple",
        GrammarTense.PastSimple => "Past Simple",
        GrammarTense.Mixed => "Mixed Practice",
        _ => string.Empty
    };

    public string ExerciseTypeTitle =>
        Result?.Settings.Type switch
        {
            ExerciseType.MultipleChoice =>
                "Multiple Choice",

            ExerciseType.FillInTheBlanks =>
                "Fill in the Blanks",

            ExerciseType.SentenceTransformation =>
                "Sentence Transformation",

            ExerciseType.Translation =>
                "Translation",

            ExerciseType.Mixed =>
                "Mixed Exercises",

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

    public int TotalQuestions =>
        Result?.TotalQuestions ?? 0;

    public int CorrectAnswers =>
        Result?.CorrectAnswers ?? 0;

    public int IncorrectAnswers =>
        Result?.IncorrectAnswers ?? 0;

    public double ScorePercentage =>
        Result?.ScorePercentage ?? 0;

    public double ScoreProgress =>
        ScorePercentage / 100.0;

    public string ScoreText =>
        $"{ScorePercentage:0.#}%";

    public string TimeSpentText
    {
        get
        {
            TimeSpan time =
                Result?.TimeSpent ?? TimeSpan.Zero;

            return time.TotalHours >= 1
                ? $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}"
                : $"{time.Minutes:00}:{time.Seconds:00}";
        }
    }

    public string MotivationMessage =>
        ScorePercentage switch
        {
            >= 100 => "Excellent!",
            >= 80 => "Very good!",
            >= 60 => "Good job!",
            >= 40 => "Keep practicing!",
            _ => "Try again!"
        };

    public string ResultDescription =>
        $"You answered {CorrectAnswers} out of " +
        $"{TotalQuestions} questions correctly.";

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Result", out var value)
            && value is ExerciseResult exerciseResult)
        {
            Result = exerciseResult;
        }
    }

    partial void OnResultChanged(ExerciseResult? value)
    {
        OnPropertyChanged(nameof(SelectedTense));
        OnPropertyChanged(nameof(TenseTitle));
        OnPropertyChanged(nameof(ExerciseTypeTitle));

        OnPropertyChanged(nameof(AccentColor));
        OnPropertyChanged(nameof(CorrectColor));
        OnPropertyChanged(nameof(IncorrectColor));
        OnPropertyChanged(nameof(CorrectBackgroundColor));
        OnPropertyChanged(nameof(IncorrectBackgroundColor));

        OnPropertyChanged(nameof(TotalQuestions));
        OnPropertyChanged(nameof(CorrectAnswers));
        OnPropertyChanged(nameof(IncorrectAnswers));

        OnPropertyChanged(nameof(ScorePercentage));
        OnPropertyChanged(nameof(ScoreProgress));
        OnPropertyChanged(nameof(ScoreText));

        OnPropertyChanged(nameof(TimeSpentText));
        OnPropertyChanged(nameof(MotivationMessage));
        OnPropertyChanged(nameof(ResultDescription));

        ReviewAnswersCommand.NotifyCanExecuteChanged();
        PracticeAgainCommand.NotifyCanExecuteChanged();
    }

    private bool HasResult()
    {
        return Result is not null;
    }

    [RelayCommand(CanExecute = nameof(HasResult))]
    private async Task ReviewAnswersAsync()
    {
        if (Result is null)
            return;

        await Shell.Current.GoToAsync(
            nameof(ExerciseReviewPage),
            new ShellNavigationQueryParameters
            {
                ["Result"] = Result
            });
    }

    [RelayCommand(CanExecute = nameof(HasResult))]
    private async Task PracticeAgainAsync()
    {
        await Shell.Current.GoToAsync("../..");
    }

    [RelayCommand]
    private async Task BackToMainMenuAsync()
    {
        await Shell.Current.Navigation.PopToRootAsync();
    }
}