using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace AvaloniaBugReport.Droid;

[Activity(
    Label = "JustTest",
    Theme = "@style/MyTheme.NoActionBar",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode,
    LaunchMode = LaunchMode.SingleInstance)]
public class MainActivity: AvaloniaMainActivity<App>
{
    private static readonly string logTag = nameof(MainActivity);
    
    protected override AppBuilder CreateAppBuilder()
    {
        return AppBuilder.Configure(AppFactory).UseAndroid();
    }
    
    private App AppFactory()
    {
        App newApp = new();
        
        return newApp;
    }
    
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        return base
            .CustomizeAppBuilder(builder)
            .WithInterFont();
    }
}