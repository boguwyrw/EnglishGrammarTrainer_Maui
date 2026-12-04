using Microsoft.Extensions.Logging;
using EnglishGrammarTrainer.Views;
using EnglishGrammarTrainer.ViewModels;
using EnglishGrammarTrainer.Services;
using CommunityToolkit.Maui;

namespace EnglishGrammarTrainer
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<MainPage>();

            builder.Services.AddSingleton<GrammarTheoryService>();
            builder.Services.AddTransient<GrammarTheoryViewModel>();

            builder.Services.AddTransient<PresentSimplePage>();
            builder.Services.AddTransient<PastSimplePage>();

            return builder.Build();
        }
    }
}
