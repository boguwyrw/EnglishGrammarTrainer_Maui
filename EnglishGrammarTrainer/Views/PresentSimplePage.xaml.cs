using EnglishGrammarTrainer.ViewModels;

namespace EnglishGrammarTrainer.Views;

public partial class PresentSimplePage : ContentPage
{
    public PresentSimplePage(GrammarTheoryViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;

        viewModel.LoadPresentSimple();
    }
}