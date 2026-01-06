namespace WeightAndNutritionTracker.Core.Models;

public class MacronutrientData
{
    public int FoodItemId { get; set; }
    public string FoodName { get; set; } = string.Empty;

    // Serving size that the nutritional data is based on
    public decimal ServingSizeGrams { get; set; } = 100; // Default to 100g
    
    // Nutritional data per serving
    public decimal CaloriesPerServing { get; set; }
    public decimal FatPerServing { get; set; }
    public decimal SaturatedFatPerServing { get; set; }
    public decimal CarbsPerServing { get; set; }
    public decimal SugarPerServing { get; set; }
    public decimal ProteinPerServing { get; set; }
    public decimal SaltPerServing { get; set; }
    public decimal FibrePerServing { get; set; }

    // Fruit/Veg serving size in grams (0 if not a fruit/vegetable)
    // Users can define their own serving size based on their dietary guidelines
    public decimal FruitVegPerServing { get; set; }
    public decimal AlcoholPerServingMl { get; set; }  // Add this - ml of pure alcohol per serving
    // Navigation property
    public ICollection<BlotterEntry> BlotterEntries { get; set; } = new List<BlotterEntry>();
}