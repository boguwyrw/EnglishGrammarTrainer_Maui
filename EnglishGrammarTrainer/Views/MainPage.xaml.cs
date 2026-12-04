using EnglishGrammarTrainer.ViewModels;

namespace EnglishGrammarTrainer.Views;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}