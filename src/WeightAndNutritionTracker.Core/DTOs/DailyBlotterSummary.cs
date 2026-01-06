namespace WeightAndNutritionTracker.Core.DTOs;

public class DailyBlotterSummary
{
    public DateTime Date { get; set; }
    public decimal TotalCalories { get; set; }
    public decimal TotalFat { get; set; }
    public decimal TotalSaturatedFat { get; set; }
    public decimal TotalCarbs { get; set; }
    public decimal TotalSugar { get; set; }
    public decimal TotalProtein { get; set; }
    public decimal TotalSalt { get; set; }
    public decimal TotalFibre { get; set; }
    public decimal TotalFruitVeg   { get; set; }  
    public decimal TotalAlcoholMl { get; set; }
}