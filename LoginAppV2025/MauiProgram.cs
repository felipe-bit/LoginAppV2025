using Microsoft.Extensions.Logging;

namespace LoginAppV2025
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
#pragma warning disable MCT001 // `.UseMauiCommunityToolkit()` Not Found on MauiAppBuilder
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(static fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

                    // CORREÇÃO: Adicionada a linha que registra a fonte de ícones
                    fonts.AddFont("Font Awesome 6 Free-Solid-900.otf", "FontAwesome");
                });
#pragma warning restore MCT001 // `.UseMauiCommunityToolkit()` Not Found on MauiAppBuilder

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}