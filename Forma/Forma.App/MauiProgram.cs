
namespace Forma.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>()
               .UseMauiCommunityToolkit(options =>
               {
                   options.SetShouldEnableSnackbarOnWindows(true);
               })
               .UseMauiCommunityToolkitMarkup()
               .UseAppConfigurations()
               .UseMsSqlServer();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
