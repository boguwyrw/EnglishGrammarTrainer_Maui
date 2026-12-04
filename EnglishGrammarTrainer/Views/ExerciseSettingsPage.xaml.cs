using EnglishGrammarTrainer.ViewModels;

namespace EnglishGrammarTrainer.Views;

public partial class ExerciseSettingsPage : ContentPage
{
    public ExerciseSettingsPage(
        ExerciseSettingsViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}