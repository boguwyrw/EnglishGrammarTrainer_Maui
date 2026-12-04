using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnglishGrammarTrainer.Views;
using EnglishGrammarTrainer.Models;

namespace EnglishGrammarTrainer.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    [RelayCommand]
    private async Task OpenPresentSimpleAsync()
    {
        await Shell.Current.GoToAsync(nameof(PresentSimplePage));
    }

    [RelayCommand]
    private async Task OpenPastSimpleAsync()
    {
        await Shell.Current.GoToAsync(nameof(PastSimplePage));
    }

    [RelayCommand]
    private async Task OpenMixedPracticeAsync()
    {
        await Shell.Current.GoToAsync(
            nameof(ExerciseSettingsPage),
            new ShellNavigationQueryParameters
            {
                ["Tense"] = GrammarTense.Mixed
            });
    }

    [RelayCommand]
    private async Task OpenProgressAsync()
    {
        await Shell.Current.GoToAsync(nameof(ProgressPage));
    }

    [RelayCommand]
    private async Task OpenSettingsAsync()
    {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }
}