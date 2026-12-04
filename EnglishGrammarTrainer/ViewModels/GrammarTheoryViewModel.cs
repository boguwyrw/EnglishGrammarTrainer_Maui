using CommunityToolkit.Mvvm.ComponentModel;
using EnglishGrammarTrainer.Models;
using EnglishGrammarTrainer.Services;
using System.Collections.ObjectModel;
using static System.Collections.Specialized.BitVector32;

namespace EnglishGrammarTrainer.ViewModels;

public partial class GrammarTheoryViewModel : ObservableObject
{
    private readonly GrammarTheoryService _theoryService;

    [ObservableProperty]
    private ObservableCollection<GrammarSection> sections = new();

    public GrammarTheoryViewModel(
        GrammarTheoryService theoryService)
    {
        _theoryService = theoryService;
    }

    public void LoadPresentSimple()
    {
        Sections = new ObservableCollection<GrammarSection>(
            _theoryService.GetPresentSimpleSections());
    }

    public void LoadPastSimple()
    {
        Sections = new ObservableCollection<GrammarSection>(
            _theoryService.GetPastSimpleSections());
    }
}