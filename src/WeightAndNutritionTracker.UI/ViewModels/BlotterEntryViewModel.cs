using WeightAndNutritionTracker.Core.Models;

namespace WeightAndNutritionTracker.UI.ViewModels;

public class BlotterEntryViewModel : ViewModelBase
{
    private BlotterEntry _entry;
    
    // Running totals - these will be calculated by the parent view model
    private decimal _runningCalories;
    private decimal _runningFat;
    private decimal _runningSaturatedFat;
    private decimal _runningCarbs;
    private decimal _runningSugar;
    private decimal _runningProtein;
    private decimal _runningSalt;
    private decimal _runningFibre;
    private decimal _runningAlcoholMl;
    private decimal _runningFruitVeg;

    public BlotterEntryViewModel(BlotterEntry entry)
    {
        _entry = entry;
    }

    public BlotterEntry Entry
    {
        get => _entry;
        set => SetProperty(ref _entry, value);
    }

    // Expose properties for binding
    public string FoodName => Entry.FoodItem?.FoodName ?? string.Empty;
    public decimal AmountGrams
    {
        get => Entry.AmountGrams;
        set
        {
            if (Entry.AmountGrams != value)
            {
                Entry.AmountGrams = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(Fat));
                OnPropertyChanged(nameof(SaturatedFat));
                OnPropertyChanged(nameof(Carbs));
                OnPropertyChanged(nameof(Sugar));
                OnPropertyChanged(nameof(Protein));
                OnPropertyChanged(nameof(Salt));
                OnPropertyChanged(nameof(Fibre));
                OnPropertyChanged(nameof(FruitVeg));
                OnPropertyChanged(nameof(AlcoholMl));
            }
        }
    }
    
    public bool ShowDividerAfter
    {
        get => Entry.ShowDividerAfter;
        set
        {
            if (Entry.ShowDividerAfter != value)
            {
                Entry.ShowDividerAfter = value;
                OnPropertyChanged();
            }
        }
    }

    // Individual calculated values
    public decimal Calories => Entry.CalculatedCalories;
    public decimal Fat => Entry.CalculatedFat;
    public decimal SaturatedFat => Entry.CalculatedSaturatedFat;
    public decimal Carbs => Entry.CalculatedCarbs;
    public decimal Sugar => Entry.CalculatedSugar;
    public decimal Protein => Entry.CalculatedProtein;
    public decimal Salt => Entry.CalculatedSalt;
    public decimal Fibre => Entry.CalculatedFibre;
    public decimal AlcoholMl => Entry.CalculatedAlcoholMl;
    public decimal FruitVeg => Entry.CalculatedFruitVeg;

    // Running totals
    public decimal RunningCalories
    {
        get => _runningCalories;
        set => SetProperty(ref _runningCalories, value);
    }

    public decimal RunningFat
    {
        get => _runningFat;
        set => SetProperty(ref _runningFat, value);
    }

    public decimal RunningSaturatedFat
    {
        get => _runningSaturatedFat;
        set => SetProperty(ref _runningSaturatedFat, value);
    }

    public decimal RunningCarbs
    {
        get => _runningCarbs;
        set => SetProperty(ref _runningCarbs, value);
    }

    public decimal RunningSugar
    {
        get => _runningSugar;
        set => SetProperty(ref _runningSugar, value);
    }

    public decimal RunningProtein
    {
        get => _runningProtein;
        set => SetProperty(ref _runningProtein, value);
    }

    public decimal RunningSalt
    {
        get => _runningSalt;
        set => SetProperty(ref _runningSalt, value);
    }

    public decimal RunningFibre
    {
        get => _runningFibre;
        set => SetProperty(ref _runningFibre, value);
    }

    public decimal RunningAlcoholMl
    {
        get => _runningAlcoholMl;
        set => SetProperty(ref _runningAlcoholMl, value);
    }

    public decimal RunningFruitVeg
    {
        get => _runningFruitVeg;
        set => SetProperty(ref _runningFruitVeg, value);
    }
}