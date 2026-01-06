using System.Windows;

namespace WeightAndNutritionTracker.UI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ShowHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.MainViewModel viewModel)
        {
            var historyWindow = new Views.StatusHistoryView
            {
                DataContext = viewModel.StatusBar,
                Owner = this
            };
            historyWindow.ShowDialog();
        }
    }
}