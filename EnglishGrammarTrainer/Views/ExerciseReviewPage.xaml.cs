using EnglishGrammarTrainer.ViewModels;

namespace EnglishGrammarTrainer.Views;

public partial class ExerciseReviewPage : ContentPage
{
    public ExerciseReviewPage(
        ExerciseReviewViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}