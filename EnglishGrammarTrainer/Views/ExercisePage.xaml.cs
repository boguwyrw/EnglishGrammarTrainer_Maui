using EnglishGrammarTrainer.ViewModels;
using System.ComponentModel;

namespace EnglishGrammarTrainer.Views;

public partial class ExercisePage : ContentPage
{
    private readonly ExerciseViewModel _viewModel;
    private RadioButton? _selectedRadioButton;

    public ExercisePage(ExerciseViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override void OnDisappearing()
    {
        _viewModel.PropertyChanged -= OnViewModelPropertyChanged;

        base.OnDisappearing();
    }

    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName ==
            nameof(ExerciseViewModel.CurrentQuestion))
        {
            ResetRadioButtonSelection();
        }
    }

    private void ResetRadioButtonSelection()
    {
        if (_selectedRadioButton is not null)
        {
            _selectedRadioButton.IsChecked = false;
            _selectedRadioButton = null;
        }
    }

    private void OnOptionCheckedChanged(
        object sender,
        CheckedChangedEventArgs e)
    {
        if (!e.Value ||
            sender is not RadioButton radioButton ||
            radioButton.Value is not string answer ||
            _viewModel.IsAnswerChecked)
        {
            return;
        }

        if (_selectedRadioButton is not null &&
            _selectedRadioButton != radioButton)
        {
            _selectedRadioButton.IsChecked = false;
        }

        _selectedRadioButton = radioButton;

        _viewModel.SelectAnswerCommand.Execute(answer);
    }
}