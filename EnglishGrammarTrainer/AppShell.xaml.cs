using EnglishGrammarTrainer.Views;

namespace EnglishGrammarTrainer;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(PresentSimplePage),
                              typeof(PresentSimplePage));

        Routing.RegisterRoute(nameof(PastSimplePage),
                              typeof(PastSimplePage));

        Routing.RegisterRoute(nameof(MixedPracticePage),
                              typeof(MixedPracticePage));

        Routing.RegisterRoute(nameof(ProgressPage),
                              typeof(ProgressPage));

        Routing.RegisterRoute(nameof(SettingsPage),
                              typeof(SettingsPage));

        Routing.RegisterRoute(nameof(ExerciseSettingsPage),
                              typeof(ExerciseSettingsPage));

        Routing.RegisterRoute(nameof(ExercisePage),
                              typeof(ExercisePage));

        Routing.RegisterRoute(nameof(ExerciseResultPage),
                              typeof(ExerciseResultPage));

        Routing.RegisterRoute(nameof(ExerciseReviewPage),
                              typeof(ExerciseReviewPage));
    }
}