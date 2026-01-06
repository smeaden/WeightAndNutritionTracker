using System.Windows;

namespace WeightAndNutritionTracker.UI.Views;

public partial class StatusHistoryView : Window
{
    public StatusHistoryView()
    {
        InitializeComponent();
        //this.Loaded += StatusHistoryView_Loaded;
    }

    private void StatusHistoryView_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.StatusBarViewModel vm)
        {
            var first = vm.MessageHistory.FirstOrDefault();
            var msg = first?.Message ?? "NULL";
            var displayMsg = first?.DisplayMessage ?? "NULL";
            
            MessageBox.Show($"MessageHistory Count: {vm.MessageHistory.Count}\n" +
                        $"First Message property: '{msg}'\n" +
                        $"First DisplayMessage property: '{displayMsg}'\n" +
                        $"First Type: {first?.Type}\n" +
                        $"First Timestamp: {first?.Timestamp}");
        }
    }

    private void CopyAllButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.StatusBarViewModel vm)
        {
            var messages = string.Join(Environment.NewLine, 
                vm.MessageHistory.Select(m => m.DisplayMessage));
            
            if (!string.IsNullOrEmpty(messages))
            {
                System.Windows.Clipboard.SetText(messages);
                MessageBox.Show($"Copied {vm.MessageHistory.Count} message(s) to clipboard", 
                    "Copied", MessageBoxButton.OK);
            }
        }
    }
}


