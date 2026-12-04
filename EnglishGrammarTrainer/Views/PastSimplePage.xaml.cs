using EnglishGrammarTrainer.ViewModels;

namespace EnglishGrammarTrainer.Views;

public partial class PastSimplePage : ContentPage
{
    public PastSimplePage(GrammarTheoryViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;

        viewModel.LoadPastSimple();
    }
}