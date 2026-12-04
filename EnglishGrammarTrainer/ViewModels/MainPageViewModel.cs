using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EnglishGrammarTrainer.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    [ObservableProperty]
    private int count = 0;

    [ObservableProperty]
    private string buttonText = "Click me";

    [RelayCommand]
    private void IncrementCount()
    {
        Count++;

        ButtonText = Count == 1
            ? $"Clicked {Count} time"
            : $"Clicked {Count} times";
    }
}