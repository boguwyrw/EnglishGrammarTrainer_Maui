using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnglishGrammarTrainer.Models;
using EnglishGrammarTrainer.Services;
using EnglishGrammarTrainer.Views;
using System.Collections.ObjectModel;

namespace EnglishGrammarTrainer.ViewModels;

public partial class GrammarTheoryViewModel : ObservableObject
{
    private readonly GrammarTheoryService _theoryService;

    private GrammarTense _currentTense;

    [ObservableProperty]
    private ObservableCollection<GrammarSection> sections = new();

    public GrammarTheoryViewModel(
        GrammarTheoryService theoryService)
    {
        _theoryService = theoryService;
    }

    public void LoadPresentSimple()
    {
        _currentTense = GrammarTense.PresentSimple;

        Sections = new ObservableCollection<GrammarSection>(
            _theoryService.GetPresentSimpleSections());
    }

    public void LoadPastSimple()
    {
        _currentTense = GrammarTense.PastSimple;

        Sections = new ObservableCollection<GrammarSection>(
            _theoryService.GetPastSimpleSections());
    }

    [RelayCommand]
    private async Task StartPracticeAsync()
    {
        await Shell.Current.GoToAsync(
            nameof(ExerciseSettingsPage),
            new ShellNavigationQueryParameters
            {
                ["Tense"] = _currentTense
            });
    }
}