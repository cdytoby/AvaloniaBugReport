using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaBugReport.Core.ViewModels;

public partial class MainWindowViewModel: ObservableObject
{
    [ObservableProperty]
    private int testInt = 5;
    
    [ObservableProperty]
    private ObservableCollection<string> testCollection = [];
    
    [ObservableProperty]
    public partial ObservableCollection<TestVmWithTime> MyTimeVmCollection { get; set; } = [];
    
    public IUIThreadExecutor? uiExecutor;
    
    private ObservableCollection<string> testList = [];
    
    public MainWindowViewModel()
    {
        testCollection.Add("Should Work 1");
        testCollection.Add("Should Work 2");
        
        Task calculateTask = Calculate();
    }
    
    private async Task Calculate()
    {
        await Task.Delay(1000);
        uiExecutor?.Call(() => TestInt = 10);
        uiExecutor?.Call(() =>
        {
            TestCollection.Add("Should Work 3");
            TestCollection.Add("Should Work 4");
        });
        
        uiExecutor?.Call(() =>
        {
            testList.Add("ListItem1");
            testList.Add("ListItem2");
            
            MyTimeVmCollection.Add(new TestVmWithTime()
            {
                Date = new(2026, 5, 1, 13, 45, 6)
            });
        });
    }
}