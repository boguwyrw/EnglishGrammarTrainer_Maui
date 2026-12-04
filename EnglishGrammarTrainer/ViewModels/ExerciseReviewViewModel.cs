using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnglishGrammarTrainer.Models;
using System.Collections.ObjectModel;

namespace EnglishGrammarTrainer.ViewModels;

public partial class ExerciseReviewViewModel
    : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private ExerciseResult? result;

    [ObservableProperty]
    private string selectedFilter = "All";

    [ObservableProperty]
    private ObservableCollection<ReviewAnswerItem>
        filteredAnswers = new();

    private List<ReviewAnswerItem> _allAnswers = new();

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

    public string AllFilterText =>
        $"All ({TotalQuestions})";

    public string CorrectFilterText =>
        $"Correct ({CorrectAnswers})";

    public string IncorrectFilterText =>
        $"Incorrect ({IncorrectAnswers})";

    public bool HasAnswers =>
        FilteredAnswers.Count > 0;

    public bool HasNoAnswers => !HasAnswers;

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Result", out var value)
            && value is ExerciseResult exerciseResult)
        {
            Result = exerciseResult;
        }
    }

    private void LoadAnswers()
    {
        _allAnswers = Result?.Answers
            .Select((answer, index) =>
                new ReviewAnswerItem
                {
                    QuestionNumber = index + 1,
                    Answer = answer
                })
            .ToList()
            ?? new List<ReviewAnswerItem>();

        SelectedFilter = "All";

        ApplyFilter();
    }

    [RelayCommand]
    private void SelectFilter(string filter)
    {
        if (filter is "All" or "Correct" or "Incorrect")
            SelectedFilter = filter;
    }

    private void ApplyFilter()
    {
        IEnumerable<ReviewAnswerItem> answers =
            _allAnswers;

        answers = SelectedFilter switch
        {
            "Correct" =>
                answers.Where(item => item.IsCorrect),

            "Incorrect" =>
                answers.Where(item => !item.IsCorrect),

            _ => answers
        };

        FilteredAnswers =
            new ObservableCollection<ReviewAnswerItem>(
                answers);

        OnPropertyChanged(nameof(HasAnswers));
        OnPropertyChanged(nameof(HasNoAnswers));
    }

    partial void OnSelectedFilterChanged(string value)
    {
        ApplyFilter();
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

        OnPropertyChanged(nameof(AllFilterText));
        OnPropertyChanged(nameof(CorrectFilterText));
        OnPropertyChanged(nameof(IncorrectFilterText));

        LoadAnswers();
    }

    [RelayCommand]
    private async Task BackToResultsAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}

public partial class ReviewAnswerItem : ObservableObject
{
    public int QuestionNumber { get; set; }

    public ExerciseAnswer Answer { get; set; } = new();

    [ObservableProperty]
    private bool isExpanded;

    public bool IsCorrect => Answer.IsCorrect;

    public bool IsIncorrect => !IsCorrect;

    public string QuestionText =>
        Answer.Question.Question;

    public string Instruction =>
        Answer.Question.Instruction;

    public string UserAnswer =>
        Answer.UserAnswer;

    public string CorrectAnswer =>
        Answer.Question.CorrectAnswers.FirstOrDefault()
        ?? string.Empty;

    public string Explanation =>
        Answer.Question.Explanation;

    public string StatusSymbol =>
        IsCorrect ? "✓" : "✕";

    public string ExerciseTypeTitle =>
        Answer.Question.Type switch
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

    public string QuestionHeader =>
        $"Question {QuestionNumber} · {ExerciseTypeTitle}";
}