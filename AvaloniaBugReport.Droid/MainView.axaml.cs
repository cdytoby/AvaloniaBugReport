using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AvaloniaBugReport.Droid;

public partial class MainView: UserControl
{
    public MainView()
    {
        InitializeComponent();
    }
    
    private void ClipboardTestClick(object? sender, RoutedEventArgs e)
    {
        TopLevel.GetTopLevel(this)?.Clipboard?.SetTextAsync("Hello World");
    }
}