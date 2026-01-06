using System.Collections.ObjectModel;
using WeightAndNutritionTracker.UI.Models;

namespace WeightAndNutritionTracker.UI.ViewModels;

public class StatusBarViewModel : ViewModelBase
{
    private const int MaxMessages = 100;
    private string _currentMessage = "Ready";
    private string _previousMessage = string.Empty;

    public StatusBarViewModel()
    {
        MessageHistory = new ObservableCollection<StatusMessage>();
    }

    public ObservableCollection<StatusMessage> MessageHistory { get; }

    public string CurrentMessage
    {
        get => _currentMessage;
        private set => SetProperty(ref _currentMessage, value);
    }

    public string PreviousMessage
    {
        get => _previousMessage;
        private set => SetProperty(ref _previousMessage, value);
    }

    public void ShowMessage(string message, StatusMessageType type = StatusMessageType.Info)
    {
        var statusMessage = new StatusMessage
        {
            Timestamp = DateTime.Now,
            Message = message,
            Type = type
        };

        // Update current and previous
        PreviousMessage = CurrentMessage;
        CurrentMessage = statusMessage.DisplayMessage;

        // Add to history
        MessageHistory.Insert(0, statusMessage);

        // Keep history limited
        while (MessageHistory.Count > MaxMessages)
        {
            MessageHistory.RemoveAt(MessageHistory.Count - 1);
        }
    }

    public void ShowInfo(string message) => ShowMessage(message, StatusMessageType.Info);
    public void ShowSuccess(string message) => ShowMessage(message, StatusMessageType.Success);
    public void ShowWarning(string message) => ShowMessage(message, StatusMessageType.Warning);
    public void ShowError(string message) => ShowMessage(message, StatusMessageType.Error);
}