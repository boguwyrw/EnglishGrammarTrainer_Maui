using EnglishGrammarTrainer.ViewModels;
using System.ComponentModel;

namespace EnglishGrammarTrainer.Views;

public partial class ExercisePage : ContentPage
{
    private readonly ExerciseViewModel _viewModel;

    private RadioButton? _selectedRadioButton;

    private bool _isSubscribed;
    private bool _isCancelling;

    public ExercisePage(ExerciseViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!_isSubscribed)
        {
            _viewModel.PropertyChanged +=
                OnViewModelPropertyChanged;

            _isSubscribed = true;
        }
    }

    protected override async void OnDisappearing()
    {
        if (_isSubscribed)
        {
            _viewModel.PropertyChanged -=
                OnViewModelPropertyChanged;

            _isSubscribed = false;
        }

        base.OnDisappearing();

        if (_isCancelling)
            return;

        _isCancelling = true;

        try
        {
            await _viewModel.CancelSessionAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            _isCancelling = false;
        }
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
            !_viewModel.CanEditAnswer)
        {
            return;
        }

        if (_selectedRadioButton is not null &&
            _selectedRadioButton != radioButton)
        {
            _selectedRadioButton.IsChecked = false;
        }

        _selectedRadioButton = radioButton;

        if (_viewModel.SelectAnswerCommand.CanExecute(answer))
        {
            _viewModel.SelectAnswerCommand.Execute(answer);
        }
    }
}