using System.Collections.ObjectModel;
using System.Windows.Input;
using WeightAndNutritionTracker.Core.DTOs;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.UI.Commands;
using WeightAndNutritionTracker.UI.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace WeightAndNutritionTracker.UI.ViewModels;

public class BlotterListViewModel : ViewModelBase
{
    private readonly IFoodBlotterRepository _blotterRepository;
    private readonly int _userId;
    private DateTime _selectedDate = DateTime.Today;

    public BlotterListViewModel(IFoodBlotterRepository blotterRepository, int userId)
    {
        _blotterRepository = blotterRepository;
        _userId = userId;
        
        RecentDays = new ObservableCollection<DailyBlotterSummary>();
        
        OpenDayCommand = new RelayCommand(OpenSelectedDay);
        PreviousDayCommand = new RelayCommand(PreviousDay);
        NextDayCommand = new RelayCommand(NextDay);
        TodayCommand = new RelayCommand(GoToToday);
        RefreshCommand = new RelayCommand(async () => await LoadRecentDaysAsync());
        
        _ = LoadRecentDaysAsync();
    }

    public ObservableCollection<DailyBlotterSummary> RecentDays { get; }

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (SetProperty(ref _selectedDate, value))
            {
                _ = LoadRecentDaysAsync();
            }
        }
    }

    public ICommand OpenDayCommand { get; }
    public ICommand PreviousDayCommand { get; }
    public ICommand NextDayCommand { get; }
    public ICommand TodayCommand { get; }
    public ICommand RefreshCommand { get; }


    private async Task LoadRecentDaysAsync()
    {
        try
        {
            RecentDays.Clear();
            
            // Load 30 days before and after selected date
            var startDate = SelectedDate.AddDays(-30);
            var endDate = SelectedDate.AddDays(30);
            
            var summaries = new List<DailyBlotterSummary>();
            
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var summary = await _blotterRepository.GetDailySummaryAsync(_userId, date);
                summaries.Add(summary);
            }
            
            // Sort by date descending (newest first) so today appears at top
            foreach (var summary in summaries.OrderByDescending(s => s.Date))
            {
                RecentDays.Add(summary);
            }

            // Debug: show first and last dates
            if (RecentDays.Any())
            {
                MessageBoxHelper.ShowInfo($"First date: {RecentDays[0].Date:yyyy-MM-dd}\nLast date: {RecentDays[RecentDays.Count - 1].Date:yyyy-MM-dd}\nTotal: {RecentDays.Count}");
            }

        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error loading days: {ex.Message}");
        }
    }





    private void OpenSelectedDay()
    {
        if (App.ServiceProvider == null) return;
        
        var blotterRepo = App.ServiceProvider.GetRequiredService<IFoodBlotterRepository>();
        var macroRepo = App.ServiceProvider.GetRequiredService<IMacronutrientRepository>();
        
        var viewModel = new DailyBlotterViewModel(blotterRepo, macroRepo, _userId, SelectedDate);
        var window = new Views.DailyBlotterView { DataContext = viewModel };
        
        window.Loaded += async (s, e) =>
        {
            try
            {
                await viewModel.LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError($"Error loading blotter: {ex.Message}");
            }
        };
        
        window.Closed += async (s, e) =>
        {
            // Refresh the list when the blotter window closes
            await LoadRecentDaysAsync();
        };
        
        window.Show();
    }

    private void PreviousDay()
    {
        SelectedDate = SelectedDate.AddDays(-1);
    }

    private void NextDay()
    {
        SelectedDate = SelectedDate.AddDays(1);
    }

    private void GoToToday()
    {
        SelectedDate = DateTime.Today;
    }
}