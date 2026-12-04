using EnglishGrammarTrainer.ViewModels;
using System.ComponentModel;

namespace EnglishGrammarTrainer.Views;

public partial class ExerciseResultPage : ContentPage
{
    private readonly ExerciseResultViewModel _viewModel;

    public ExerciseResultPage(
        ExerciseResultViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;

        ScoreRing.Drawable =
            new ScoreRingDrawable(_viewModel);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;

        ScoreRing.Invalidate();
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
                nameof(ExerciseResultViewModel.ScoreProgress)
            || e.PropertyName ==
                nameof(ExerciseResultViewModel.AccentColor))
        {
            ScoreRing.Invalidate();
        }
    }

    private sealed class ScoreRingDrawable : IDrawable
    {
        private readonly ExerciseResultViewModel _viewModel;

        public ScoreRingDrawable(
            ExerciseResultViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            const float strokeWidth = 13;

            float diameter =
                Math.Min(dirtyRect.Width, dirtyRect.Height)
                - strokeWidth - 8;

            if (diameter <= 0)
                return;

            float x = dirtyRect.X +
                (dirtyRect.Width - diameter) / 2;

            float y = dirtyRect.Y +
                (dirtyRect.Height - diameter) / 2;

            canvas.StrokeSize = strokeWidth;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeColor = Color.FromArgb("#E2E8F0");

            canvas.DrawEllipse(x, y, diameter, diameter);

            float progress = (float)Math.Clamp(
                _viewModel.ScoreProgress, 0, 1);

            if (progress <= 0)
                return;

            canvas.StrokeColor = _viewModel.AccentColor;

            if (progress >= 1)
            {
                canvas.DrawEllipse(x, y, diameter, diameter);
                return;
            }

            canvas.DrawArc(
                x,
                y,
                diameter,
                diameter,
                90,
                90 - progress * 360,
                true,
                false);
        }
    }
}