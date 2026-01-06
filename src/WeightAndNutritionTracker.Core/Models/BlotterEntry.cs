namespace WeightAndNutritionTracker.Core.Models;

public class BlotterEntry
{
    public int EntryId { get; set; }
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public int FoodItemId { get; set; }
    public decimal AmountGrams { get; set; }

    public int SortOrder { get; set; }
    public bool ShowDividerAfter { get; set; } // Shows a visual divider line after this row
    

    // Navigation properties
    public User User { get; set; } = null!;
    public MacronutrientData FoodItem { get; set; } = null!;
    
    // Calculated properties (not stored in DB, calculated on-the-fly)
    // Formula: (NutritionalValuePerServing / ServingSizeGrams) * AmountGrams
    public decimal CalculatedCalories => (FoodItem.CaloriesPerServing / FoodItem.ServingSizeGrams) * AmountGrams;
    public decimal CalculatedFat => (FoodItem.FatPerServing / FoodItem.ServingSizeGrams) * AmountGrams;
    public decimal CalculatedSaturatedFat => (FoodItem.SaturatedFatPerServing / FoodItem.ServingSizeGrams) * AmountGrams;
    public decimal CalculatedCarbs => (FoodItem.CarbsPerServing / FoodItem.ServingSizeGrams) * AmountGrams;
    public decimal CalculatedSugar => (FoodItem.SugarPerServing / FoodItem.ServingSizeGrams) * AmountGrams;
    public decimal CalculatedProtein => (FoodItem.ProteinPerServing / FoodItem.ServingSizeGrams) * AmountGrams;
    public decimal CalculatedSalt => (FoodItem.SaltPerServing / FoodItem.ServingSizeGrams) * AmountGrams;
    public decimal CalculatedFibre => (FoodItem.FibrePerServing / FoodItem.ServingSizeGrams) * AmountGrams;


    // Fruit/Veg grams contributed by this entry
    public decimal CalculatedFruitVeg => (FoodItem.FruitVegPerServing / FoodItem.ServingSizeGrams) * AmountGrams;

    public decimal CalculatedAlcoholMl => (FoodItem.AlcoholPerServingMl / FoodItem.ServingSizeGrams) * AmountGrams;  // Add this

}
