using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnglishGrammarTrainer.Models;
using EnglishGrammarTrainer.Views;

namespace EnglishGrammarTrainer.ViewModels;

public partial class ExerciseSettingsViewModel
    : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private GrammarTense selectedTense =
        GrammarTense.PresentSimple;

    [ObservableProperty]
    private ExerciseType selectedExerciseType =
        ExerciseType.MultipleChoice;

    [ObservableProperty]
    private int selectedQuestionCount = 10;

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

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Tense", out var value)
            && value is GrammarTense tense)
        {
            SelectedTense = tense;
        }
    }

    partial void OnSelectedTenseChanged(GrammarTense value)
    {
        OnPropertyChanged(nameof(TenseTitle));
        OnPropertyChanged(nameof(AccentColor));
    }

    [RelayCommand]
    private void SelectExerciseType(ExerciseType type)
    {
        SelectedExerciseType = type;
    }

    [RelayCommand]
    private void SelectQuestionCount(int count)
    {
        if (count is 5 or 10 or 15 or 20)
            SelectedQuestionCount = count;
    }

    public ExerciseSettings CreateSettings()
    {
        return new ExerciseSettings
        {
            Tense = SelectedTense,
            Type = SelectedExerciseType,
            QuestionCount = SelectedQuestionCount
        };
    }

    [RelayCommand]
    private async Task StartPracticeAsync()
    {
        var settings = CreateSettings();

        await Shell.Current.GoToAsync(
            nameof(ExercisePage),
            new ShellNavigationQueryParameters
            {
                ["Settings"] = settings
            });
    }
}