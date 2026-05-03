using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaBugReport.Core.ViewModels;

public partial class TestVmWithTime: ObservableObject
{
    [ObservableProperty]
    public required partial DateTime Date { get; set; }
}