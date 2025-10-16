using MauiVision.Configuration;
using MauiVision.Services;
using MauiVision.ViewModels;
using MauiVision.Views;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using VisionAnnotation.Service.Interfaces;
using VisionAnnotation.Service.Services;

namespace MauiVision
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
                    .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.RegisterServices().RegisterViewModels().RegisterViews();
            return builder.Build();
        }

        public static MauiAppBuilder RegisterServices(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransient<IVisionAnnotator, SkiaVisionAnnotator>();
            mauiAppBuilder.Services.AddTransient<IAiVision, AzureAiVision>();
            mauiAppBuilder.Services.AddSingleton<ISettings, ApplicationSettings>();
            mauiAppBuilder.Services.AddTransient<IAlertDialogService, DefaultMauiAlertDialogService>();
            // More services registered here.
            return mauiAppBuilder;
        }

        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddSingleton<MainViewModel>();
            // More view-models registered here.
            return mauiAppBuilder;
        }

        public static MauiAppBuilder RegisterViews(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddSingleton<MainView>();
            // More views registered here.
            return mauiAppBuilder;
        }
    }
}