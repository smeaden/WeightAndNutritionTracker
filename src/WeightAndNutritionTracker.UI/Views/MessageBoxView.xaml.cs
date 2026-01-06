using System.Windows;

namespace WeightAndNutritionTracker.UI.Views;

public partial class MessageBoxView : Window
{
    public MessageBoxView(string message, string title)
    {
        InitializeComponent();
        DataContext = new { Message = message, Title = title };
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}