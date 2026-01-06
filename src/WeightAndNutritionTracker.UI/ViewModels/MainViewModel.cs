using System.Windows;
using System.Windows.Input;
using WeightAndNutritionTracker.UI.Commands;
using WeightAndNutritionTracker.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;  // Add this line
using WeightAndNutritionTracker.UI.ViewModels;   // Add this line too
using WeightAndNutritionTracker.UI.Helpers;  // Add this


namespace WeightAndNutritionTracker.UI.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IDataExportService _exportService;
    private object? _currentView;
    private int _currentUserId = 1; // Default user for now

    public StatusBarViewModel StatusBar { get; } = new StatusBarViewModel();

    public MainViewModel(IDataExportService exportService)
    {
        _exportService = exportService;

        // Initialize commands
        ShowWeightObservationsCommand = new RelayCommand(ShowWeightObservations);
        ShowDailyBlotterCommand = new RelayCommand(ShowDailyBlotter);
        ShowMacronutrientsCommand = new RelayCommand(ShowMacronutrients);
        ExportCommand = new RelayCommand(async () => await ExportDataAsync());
        ImportCommand = new RelayCommand(async () => await ImportDataAsync());
        ExitCommand = new RelayCommand(Exit);
    }

    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public int CurrentUserId
    {
        get => _currentUserId;
        set => SetProperty(ref _currentUserId, value);
    }

    public ICommand ShowWeightObservationsCommand { get; }
    public ICommand ShowDailyBlotterCommand { get; }
    public ICommand ShowMacronutrientsCommand { get; }
    public ICommand ExportCommand { get; }
    public ICommand ImportCommand { get; }
    public ICommand ExitCommand { get; }
    private void ShowWeightObservations()
    {
        if (App.ServiceProvider == null) return;
        
        var weightRepo = App.ServiceProvider.GetRequiredService<IWeightObservationRepository>();
        var viewModel = new WeightObservationsViewModel(weightRepo, CurrentUserId);
        var view = new Views.WeightObservationsView { DataContext = viewModel };
        CurrentView = view;
        }

    private void ShowDailyBlotter()
    {
        try
        {
            if (App.ServiceProvider == null)
            {
                MessageBoxHelper.ShowError("Service provider not initialized");
                return;
            }
            
            var blotterRepo = App.ServiceProvider.GetRequiredService<IFoodBlotterRepository>();
            var viewModel = new BlotterListViewModel(blotterRepo, CurrentUserId);
            var view = new Views.BlotterListView { DataContext = viewModel };
            CurrentView = view;
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error opening food blotter: {ex.Message}\n\n{ex.StackTrace}");
        }
    }


    private void ShowMacronutrients()
    {
        if (App.ServiceProvider == null) return;
        
        var macroRepo = App.ServiceProvider.GetRequiredService<IMacronutrientRepository>();
        var viewModel = new MacronutrientsViewModel(macroRepo);
        var view = new Views.MacronutrientsView { DataContext = viewModel };
        CurrentView = view;
    }

    private async Task ExportDataAsync()
    {
        try
        {
            var exportPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "exports");
            var fullPath = System.IO.Path.GetFullPath(exportPath);
            
            await _exportService.ExportAllToCsvAsync(fullPath);
            MessageBoxHelper.ShowSuccess($"Data exported to: {fullPath}");  // Changed
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error exporting data: {ex.Message}");  // Changed
        }
    }

    private async Task ImportDataAsync()
    {
        if (!MessageBoxHelper.ShowConfirm(  // Changed
            "This will replace all existing data with data from CSV files. Continue?",
            "Confirm Import"))
            return;

        try
        {
            var importPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "exports");
            var fullPath = System.IO.Path.GetFullPath(importPath);
            
            await _exportService.ImportAllFromCsvAsync(fullPath);
            MessageBoxHelper.ShowSuccess($"Data imported from: {fullPath}");  // Changed
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error importing data: {ex.Message}");  // Changed
        }
    }

    private void Exit()
    {
        Application.Current.Shutdown();
    }
}