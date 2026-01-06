using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.UI.Commands;
using WeightAndNutritionTracker.UI.Helpers;

namespace WeightAndNutritionTracker.UI.ViewModels;

public class MacronutrientsViewModel : ViewModelBase
{
    private readonly IMacronutrientRepository _repository;
    private MacronutrientData? _selectedFood;
    private string _foodName = string.Empty;
    private decimal? _servingSizeGrams = 100; // Default to 100g

    private decimal? _calories;      // Changed from decimal to decimal?
    private decimal? _fat;           // Changed from decimal to decimal?
    private decimal? _saturatedFat;  // Changed from decimal to decimal?
    private decimal? _carbs;         // Changed from decimal to decimal?
    private decimal? _sugar;         // Changed from decimal to decimal?
    private decimal? _protein;       // Changed from decimal to decimal?
    private decimal? _salt;          // Changed from decimal to decimal?
    private decimal? _fibre;         // Changed from decimal to decimal?
    private decimal? _fruitVeg;
    private decimal? _alcoholMl;
     private string _searchTerm = string.Empty;

    public MacronutrientsViewModel(IMacronutrientRepository repository)
    {
        _repository = repository;
        
        Foods = new ObservableCollection<MacronutrientData>();
        
        AddCommand = new RelayCommand(async () => await AddFoodAsync(), CanAdd);
        UpdateCommand = new RelayCommand(async () => await UpdateFoodAsync(), CanUpdate);
        DeleteCommand = new RelayCommand(async () => await DeleteFoodAsync(), CanDelete);
        RefreshCommand = new RelayCommand(async () => await LoadFoodsAsync());
        SearchCommand = new RelayCommand(async () => await SearchFoodsAsync());
        ClearSearchCommand = new RelayCommand(async () => await ClearSearchAsync());
        ImportFromCsvCommand = new RelayCommand(async () => await ImportFromCsvAsync());
        // Load data on initialization
        _ = LoadFoodsAsync();
    }

    public ObservableCollection<MacronutrientData> Foods { get; }

    public MacronutrientData? SelectedFood
    {
        get => _selectedFood;
        set
        {
            if (SetProperty(ref _selectedFood, value) && value != null)
            {
                // Populate form with selected food
                FoodName = value.FoodName;
                ServingSizeGrams = value.ServingSizeGrams;
                Calories = value.CaloriesPerServing;
                Fat = value.FatPerServing;
                SaturatedFat = value.SaturatedFatPerServing;
                Carbs = value.CarbsPerServing;
                Sugar = value.SugarPerServing;
                Protein = value.ProteinPerServing;
                Salt = value.SaltPerServing;
                Fibre = value.FibrePerServing;
                FruitVeg = value.FruitVegPerServing;
                AlcoholMl = value.AlcoholPerServingMl;
            }
        }
    }

    public string FoodName
    {
        get => _foodName;
        set => SetProperty(ref _foodName, value);
    }

    public decimal? ServingSizeGrams
    {
        get => _servingSizeGrams;
        set => SetProperty(ref _servingSizeGrams, value);
    }

    public decimal? Calories
    {
        get => _calories;
        set => SetProperty(ref _calories, value);
    }

    public decimal? Fat
    {
        get => _fat;
        set => SetProperty(ref _fat, value);
    }

    public decimal? SaturatedFat
    {
        get => _saturatedFat;
        set => SetProperty(ref _saturatedFat, value);
    }

    public decimal? Carbs
    {
        get => _carbs;
        set => SetProperty(ref _carbs, value);
    }

    public decimal? Sugar
    {
        get => _sugar;
        set => SetProperty(ref _sugar, value);
    }

    public decimal? Protein
    {
        get => _protein;
        set => SetProperty(ref _protein, value);
    }

    public decimal? Salt
    {
        get => _salt;
        set => SetProperty(ref _salt, value);
    }

    public decimal? Fibre
    {
        get => _fibre;
        set => SetProperty(ref _fibre, value);
    }

    public decimal? FruitVeg
    {
        get => _fruitVeg;
        set => SetProperty(ref _fruitVeg, value);
    }

    public decimal? AlcoholMl
    {
        get => _alcoholMl;
        set => SetProperty(ref _alcoholMl, value);
    }

    public string SearchTerm
    {
        get => _searchTerm;
        set => SetProperty(ref _searchTerm, value);
    }


    public ICommand AddCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand ClearSearchCommand { get; }
    public ICommand ImportFromCsvCommand { get; }

    private async Task LoadFoodsAsync()
    {
        try
        {
            var foods = await _repository.GetAllAsync();
            Foods.Clear();
            foreach (var food in foods.OrderBy(f => f.FoodName))
            {
                Foods.Add(food);
            }
        }
        catch (Exception ex)
        {
            //MessageBox.Show($"Error loading foods: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            MessageBoxHelper.ShowError($"Error loading foods: {ex.Message}");
        }
    }

    private async Task SearchFoodsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchTerm))
        {
            await LoadFoodsAsync();
            return;
        }

        try
        {
            var foods = await _repository.SearchByNameAsync(SearchTerm);
            Foods.Clear();
            foreach (var food in foods)
            {
                Foods.Add(food);
            }
        }
        catch (Exception ex)
        {
            //MessageBox.Show($"Error searching foods: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            MessageBoxHelper.ShowError($"Error loading foods: {ex.Message}");
        }
    }

    private async Task ClearSearchAsync()
    {
        SearchTerm = string.Empty;
        await LoadFoodsAsync();
    }

    private async Task ImportFromCsvAsync()
    {
        try
        {
            // Use OpenFileDialog to select CSV file
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Select Macronutrient CSV File"
            };

            if (dialog.ShowDialog() != true)
                return;

            var importService = new WeightAndNutritionTracker.Data.Services.MacronutrientCsvImportService();
            var records = await importService.ImportFromCsvAsync(dialog.FileName);

            // Ask for confirmation
            if (!MessageBoxHelper.ShowConfirm(
                $"Found {records.Count} food items in the CSV file.\n\nThis will add all items to the database. Continue?",
                "Confirm Import"))
                return;

            // Import all records
            int successCount = 0;
            int errorCount = 0;
            var errors = new List<string>();

            foreach (var record in records)
            {
                try
                {
                    // Check if food already exists
                    var existing = await _repository.GetByFoodNameAsync(record.FoodName);
                    if (existing != null)
                    {
                        errors.Add($"'{record.FoodName}' already exists - skipped");
                        errorCount++;
                        continue;
                    }

                    await _repository.AddAsync(record);
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"'{record.FoodName}': {ex.Message}");
                    errorCount++;
                }
            }

            await LoadFoodsAsync();

            // Show summary
            var summary = $"Import complete!\n\nSuccessfully imported: {successCount}\nSkipped/Errors: {errorCount}";
            
            if (errors.Any() && errors.Count <= 10)
            {
                summary += "\n\nErrors:\n" + string.Join("\n", errors);
            }
            else if (errors.Any())
            {
                summary += $"\n\n{errors.Count} errors occurred. Check the details.";
            }

            MessageBoxHelper.ShowSuccess(summary);
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError($"Error importing CSV: {ex.Message}");
        }
    }


    private bool CanAdd()
    {
        return !string.IsNullOrWhiteSpace(FoodName) && Calories.HasValue && Calories >= 0;
    }

    private async Task AddFoodAsync()
    {
        try
        {
            var food = new MacronutrientData
            {
                FoodName = FoodName.Trim(),
                ServingSizeGrams = ServingSizeGrams ?? 100,
                CaloriesPerServing = Calories ?? 0,
                FatPerServing = Fat ?? 0,
                SaturatedFatPerServing = SaturatedFat ?? 0,
                CarbsPerServing = Carbs ?? 0,
                SugarPerServing = Sugar ?? 0,
                ProteinPerServing = Protein ?? 0,
                SaltPerServing = Salt ?? 0,
                FibrePerServing = Fibre ?? 0,
                FruitVegPerServing = FruitVeg ?? 0,
                AlcoholPerServingMl = AlcoholMl ?? 0
            };

            await _repository.AddAsync(food);
            await LoadFoodsAsync();
            ClearForm();
            
            MessageBoxHelper.ShowSuccess("Food item added successfully!");  // This should NOT show a dialog
        }
        catch (Exception ex)
        {
            //MessageBox.Show($"Error adding food: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            MessageBoxHelper.ShowError($"Error loading foods: {ex.Message}");

        }
    }

    private bool CanUpdate()
    {
        return SelectedFood != null && !string.IsNullOrWhiteSpace(FoodName) && Calories.HasValue && Calories >= 0;
    }

    private async Task UpdateFoodAsync()
    {
        if (SelectedFood == null) return;

        try
        {
            SelectedFood.FoodName = FoodName.Trim();
            SelectedFood.ServingSizeGrams = ServingSizeGrams ?? 100;
            SelectedFood.CaloriesPerServing = Calories ?? 0;
            SelectedFood.FatPerServing = Fat ?? 0;
            SelectedFood.SaturatedFatPerServing = SaturatedFat ?? 0;
            SelectedFood.CarbsPerServing = Carbs ?? 0;
            SelectedFood.SugarPerServing = Sugar ?? 0;
            SelectedFood.ProteinPerServing = Protein ?? 0;
            SelectedFood.SaltPerServing = Salt ?? 0;
            SelectedFood.FibrePerServing = Fibre ?? 0;
            SelectedFood.FruitVegPerServing  = FruitVeg ?? 0;
            SelectedFood.AlcoholPerServingMl = AlcoholMl ?? 0;

            await _repository.UpdateAsync(SelectedFood);
            await LoadFoodsAsync();
            ClearForm();
            
            MessageBoxHelper.ShowSuccess("Food item updated successfully!");  // This should NOT show a dialog
        }
        catch (Exception ex)
        {
            //MessageBox.Show($"Error updating food: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            MessageBoxHelper.ShowError($"Error loading foods: {ex.Message}");
        }
    }

    private bool CanDelete()
    {
        return SelectedFood != null;
    }

    private async Task DeleteFoodAsync()
    {
        if (SelectedFood == null) return;

        var result = MessageBox.Show(
            $"Are you sure you want to delete '{SelectedFood.FoodName}'?\n\nThis will affect any existing blotter entries that reference this food.",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await _repository.DeleteAsync(SelectedFood.FoodItemId);
            await LoadFoodsAsync();
            ClearForm();
            
            MessageBoxHelper.ShowSuccess("Food item deleted successfully!");  // This should NOT show a dialog
        }
        catch (Exception ex)
        {
            //MessageBox.Show($"Error deleting food: {ex.Message}\n\nNote: You cannot delete foods that are referenced in blotter entries.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            MessageBoxHelper.ShowError($"Error loading foods: {ex.Message}");

        }
    }

    private void ClearForm()
    {
        SelectedFood = null;
        FoodName = string.Empty;
        ServingSizeGrams = 100; // Default to 100g
        Calories = null;
        Fat = null;
        SaturatedFat = null;
        Carbs = null;
        Sugar = null;
        Protein = null;
        Salt = null;
        Fibre = null;
        FruitVeg = null;
        AlcoholMl = null;
    }
}