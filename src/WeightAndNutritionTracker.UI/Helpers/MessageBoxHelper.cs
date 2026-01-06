using System.Windows;
using WeightAndNutritionTracker.UI.Views;
using WeightAndNutritionTracker.UI.ViewModels;

namespace WeightAndNutritionTracker.UI.Helpers;

public static class MessageBoxHelper
{
    private static StatusBarViewModel? _statusBar;

    public static void Initialize(StatusBarViewModel statusBar)
    {
        _statusBar = statusBar;
    }

    public static void ShowError(string message, string title = "Error")
    {
        _statusBar?.ShowError(message);
        var messageBox = new MessageBoxView(message, title);
        messageBox.ShowDialog();
    }

    public static void ShowInfo(string message)
    {
        _statusBar?.ShowInfo(message);
    }

    public static void ShowSuccess(string message)
    {
        _statusBar?.ShowSuccess(message);
    }

    public static void ShowWarning(string message)
    {
        _statusBar?.ShowWarning(message);
    }

    public static bool ShowConfirm(string message, string title = "Confirm")
    {
        var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }
}