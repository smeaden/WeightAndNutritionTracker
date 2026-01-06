using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.UI.Commands;
using WeightAndNutritionTracker.UI.Helpers;

namespace WeightAndNutritionTracker.UI.ViewModels;

public class DailyBlotterViewModel : ViewModelBase
{
    private readonly IFoodBlotterRepository _blotterRepository;
    private readonly IMacronutrientRepository _macroRepository;
    private readonly int _userId;
    private DateTime _date;
    private MacronutrientData? _selectedFood;
    private decimal _amount = 100;
    private BlotterEntryViewModel? _selectedEntry;

    public DailyBlotterViewModel(
        IFoodBlotterRepository blotterRepository,
        IMacronutrientRepository macroRepository,
        int userId,
        DateTime date)
    {
        _blotterRepository = blotterRepository;
        _macroRepository = macroRepository;
        _userId = userId;
        _date = date.Date;

        Entries = new ObservableCollection<BlotterEntryViewModel>();
        AvailableFoods = new ObservableCollection<MacronutrientData>();

        AddEntryCommand = new RelayCommand(async () => await AddEntryAsync(), CanAddEntry);
        DeleteSelectedCommand = new RelayCommand(async () => await DeleteSelectedAsync(), () => SelectedEntry != null);
        InsertDividerCommand = new RelayCommand(async () => await InsertDividerAsync(), () => SelectedEntry != null);
        SaveCommand = new RelayCommand(async () => await SaveAsync());
        CopyCommand = new RelayCommand(CopyToClipboard, () => Entries.Any());
        PasteCommand = new RelayCommand(async () => await PasteFromClipboardAsync());

        MoveUpCommand = new RelayCommand(async () => await MoveUpAsync(), CanMoveUp);
        MoveDownCommand = new RelayCommand(async () => await MoveDownAsync(), CanMoveDown);

        /* 
        _ = Task.Run(async () =>
        {
            try
            {
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    var errorMsg = $"Error in LoadDataAsync: {ex.Message}\n\n{ex.StackTrace}";
                    var msgBox = new Views.MessageBoxView(errorMsg, "Error");
                    msgBox.ShowDialog();
                });
            }
        }); 
        */

    }

    public ObservableCollection<BlotterEntryViewModel> Entries { get; }
    public ObservableCollection<MacronutrientData> AvailableFoods { get; }

    public DateTime Date
    {
        get => _date;
        set => SetProperty(ref _date, value.Date);
    }

    public string WindowTitle => $"Food Blotter - {Date:dddd, dd MMMM yyyy}";

    public MacronutrientData? SelectedFood
    {
        get => _selectedFood;
        set => SetProperty(ref _selectedFood, value);
    }

    public decimal Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public BlotterEntryViewModel? SelectedEntry
    {
        get => _selectedEntry;
        set => SetProperty(ref _selectedEntry, value);
    }

    // Daily totals
    public decimal TotalCalories => Entries.Sum(e => e.Calories);
    public decimal TotalFat => Entries.Sum(e => e.Fat);
    public decimal TotalSaturatedFat => Entries.Sum(e => e.SaturatedFat);
    public decimal TotalCarbs => Entries.Sum(e => e.Carbs);
    public decimal TotalSugar => Entries.Sum(e => e.Sugar);
    public decimal TotalProtein => Entries.Sum(e => e.Protein);
    public decimal TotalSalt => Entries.Sum(e => e.Salt);
    public decimal TotalFibre => Entries.Sum(e => e.Fibre);
    public decimal TotalAlcoholMl => Entries.Sum(e => e.AlcoholMl);
    public decimal TotalFruitVeg => Entries.Sum(e => e.FruitVeg);

    public ICommand AddEntryCommand { get; }
    public ICommand DeleteSelectedCommand { get; }
    public ICommand InsertDividerCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CopyCommand { get; }
    public ICommand PasteCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }


    private void CopyToClipboard()
    {
        try
        {
            if (!Entries.Any())
            {
                MessageBoxHelper.ShowInfo("No entries to copy");
                return;
            }

            var selectedEntries = SelectedEntry != null 
                ? new[] { SelectedEntry } 
                : Entries.ToArray();

            var lines = new List<string>();
            
            foreach (var entry in selectedEntries)
            {
                var line = string.Join("\t",
                    entry.FoodName,
                    entry.AmountGrams.ToString("F1"),
                    entry.ShowDividerAfter ? "1" : "0"
                );
                lines.Add(line);
            }

            var text = string.Join(Environment.NewLine, lines);
            System.Windows.Clipboard.SetText(text);
            
            MessageBoxHelper.ShowSuccess($"Copied {selectedEntries.Length} entry(ies) to clipboard");
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error copying to clipboard: {ex.Message}");
        }
    }

    private async Task PasteFromClipboardAsync()
    {
        try
        {
            if (!System.Windows.Clipboard.ContainsText())
            {
                MessageBoxHelper.ShowInfo("Clipboard does not contain text");
                return;
            }

            var text = System.Windows.Clipboard.GetText();
            var lines = text.Split(new[] { Environment.NewLine, "\n" }, StringSplitOptions.RemoveEmptyEntries);
            
            int addedCount = 0;
            int errorCount = 0;

            foreach (var line in lines)
            {
                var parts = line.Split('\t');
                
                if (parts.Length < 2)
                    continue;

                var foodName = parts[0].Trim();
                
                if (!decimal.TryParse(parts[1], out var amount))
                    continue;

                // Find the food by name
                var food = AvailableFoods.FirstOrDefault(f => 
                    f.FoodName.Equals(foodName, StringComparison.OrdinalIgnoreCase));
                
                if (food == null)
                {
                    errorCount++;
                    continue;
                }

                var showDivider = parts.Length > 2 && parts[2] == "1";

                // Create new entry
                var entry = new BlotterEntry
                {
                    UserId = _userId,
                    Date = Date,
                    FoodItemId = food.FoodItemId,
                    AmountGrams = amount,
                    SortOrder = Entries.Count,
                    ShowDividerAfter = showDivider,
                    FoodItem = food
                };

                var added = await _blotterRepository.AddAsync(entry);
                Entries.Add(new BlotterEntryViewModel(added));
                addedCount++;
            }

            CalculateRunningTotals();
            UpdateTotals();

            if (addedCount > 0)
            {
                MessageBoxHelper.ShowSuccess($"Pasted {addedCount} entry(ies)");
            }
            
            if (errorCount > 0)
            {
                MessageBoxHelper.ShowWarning($"{errorCount} entry(ies) could not be pasted (food not found)");
            }
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error pasting from clipboard: {ex.Message}");
        }
    }

    public async Task LoadDataAsync()
    {
        try
        {
            // Load available foods
            var foods = await _macroRepository.GetAllAsync();
            AvailableFoods.Clear();
            foreach (var food in foods.OrderBy(f => f.FoodName))
            {
                AvailableFoods.Add(food);
            }

            // Load blotter entries for this date
            var entries = await _blotterRepository.GetByUserIdAndDateAsync(_userId, Date);
            Entries.Clear();
            foreach (var entry in entries)
            {
                Entries.Add(new BlotterEntryViewModel(entry));
            }

            CalculateRunningTotals();
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error loading data: {ex.Message}");
        }
    }

    private bool CanAddEntry()
    {
        return SelectedFood != null && Amount > 0;
    }

    private async Task AddEntryAsync()
    {
        if (SelectedFood == null) return;

        try
        {
            var entry = new BlotterEntry
            {
                UserId = _userId,
                Date = Date,
                FoodItemId = SelectedFood.FoodItemId,
                AmountGrams = Amount,
                SortOrder = Entries.Count,
                ShowDividerAfter = false,
                FoodItem = SelectedFood
            };

            var added = await _blotterRepository.AddAsync(entry);
            Entries.Add(new BlotterEntryViewModel(added));
            
            CalculateRunningTotals();
            UpdateTotals();

            // Reset form
            Amount = 100;
            SelectedFood = null;

            MessageBoxHelper.ShowSuccess("Entry added");
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error adding entry: {ex.Message}");
        }
    }

    private async Task DeleteSelectedAsync()
    {
        if (SelectedEntry == null) return;

        try
        {
            await _blotterRepository.DeleteAsync(SelectedEntry.Entry.EntryId);
            Entries.Remove(SelectedEntry);
            
            // Reorder
            for (int i = 0; i < Entries.Count; i++)
            {
                Entries[i].Entry.SortOrder = i;
            }

            await SaveAsync();
            CalculateRunningTotals();
            UpdateTotals();

            MessageBoxHelper.ShowSuccess("Entry deleted");
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error deleting entry: {ex.Message}");
        }
    }

    private async Task InsertDividerAsync()
    {
        if (SelectedEntry == null) return;

        try
        {
            SelectedEntry.ShowDividerAfter = !SelectedEntry.ShowDividerAfter;
            await _blotterRepository.UpdateAsync(SelectedEntry.Entry);
            
            MessageBoxHelper.ShowSuccess(SelectedEntry.ShowDividerAfter ? "Divider added" : "Divider removed");
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error toggling divider: {ex.Message}");
        }
    }

    private async Task SaveAsync()
    {
        try
        {
            foreach (var entry in Entries)
            {
                await _blotterRepository.UpdateAsync(entry.Entry);
            }
            
            MessageBoxHelper.ShowSuccess("Saved");
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error saving: {ex.Message}");
        }
    }

    private void CalculateRunningTotals()
    {
        decimal runCal = 0, runFat = 0, runSat = 0, runCarbs = 0;
        decimal runSugar = 0, runProtein = 0, runSalt = 0, runFibre = 0;
        decimal runAlcohol = 0, runFruitVeg = 0;

        foreach (var entry in Entries)
        {
            runCal += entry.Calories;
            runFat += entry.Fat;
            runSat += entry.SaturatedFat;
            runCarbs += entry.Carbs;
            runSugar += entry.Sugar;
            runProtein += entry.Protein;
            runSalt += entry.Salt;
            runFibre += entry.Fibre;
            runAlcohol += entry.AlcoholMl;
            runFruitVeg += entry.FruitVeg;

            entry.RunningCalories = runCal;
            entry.RunningFat = runFat;
            entry.RunningSaturatedFat = runSat;
            entry.RunningCarbs = runCarbs;
            entry.RunningSugar = runSugar;
            entry.RunningProtein = runProtein;
            entry.RunningSalt = runSalt;
            entry.RunningFibre = runFibre;
            entry.RunningAlcoholMl = runAlcohol;
            entry.RunningFruitVeg = runFruitVeg;
        }
    }

    private void UpdateTotals()
    {
        OnPropertyChanged(nameof(TotalCalories));
        OnPropertyChanged(nameof(TotalFat));
        OnPropertyChanged(nameof(TotalSaturatedFat));
        OnPropertyChanged(nameof(TotalCarbs));
        OnPropertyChanged(nameof(TotalSugar));
        OnPropertyChanged(nameof(TotalProtein));
        OnPropertyChanged(nameof(TotalSalt));
        OnPropertyChanged(nameof(TotalFibre));
        OnPropertyChanged(nameof(TotalAlcoholMl));
        OnPropertyChanged(nameof(TotalFruitVeg));
    }

    // Add these methods at the end of the class:
    private bool CanMoveUp()
    {
        return SelectedEntry != null && Entries.IndexOf(SelectedEntry) > 0;
    }

    private async Task MoveUpAsync()
    {
        if (SelectedEntry == null) return;

        var index = Entries.IndexOf(SelectedEntry);
        if (index <= 0) return;

        // Swap with previous entry
        Entries.Move(index, index - 1);

        // Update sort orders
        for (int i = 0; i < Entries.Count; i++)
        {
            Entries[i].Entry.SortOrder = i;
        }

        await SaveAsync();
        CalculateRunningTotals();
    }

    private bool CanMoveDown()
    {
        return SelectedEntry != null && Entries.IndexOf(SelectedEntry) < Entries.Count - 1;
    }

    private async Task MoveDownAsync()
    {
        if (SelectedEntry == null) return;

        var index = Entries.IndexOf(SelectedEntry);
        if (index < 0 || index >= Entries.Count - 1) return;

        // Swap with next entry
        Entries.Move(index, index + 1);

        // Update sort orders
        for (int i = 0; i < Entries.Count; i++)
        {
            Entries[i].Entry.SortOrder = i;
        }

        await SaveAsync();
        CalculateRunningTotals();
    }

}