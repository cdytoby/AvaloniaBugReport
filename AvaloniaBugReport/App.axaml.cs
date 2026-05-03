using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using AvaloniaBugReport.Core.ViewModels;
using AvaloniaBugReport.Views;

namespace AvaloniaBugReport;

public partial class App: Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }
    
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel() { uiExecutor = new UIExecutor() },
            };
        }
        
        base.OnFrameworkInitializationCompleted();
    }
}