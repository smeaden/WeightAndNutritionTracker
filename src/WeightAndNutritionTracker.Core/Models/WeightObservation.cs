namespace WeightAndNutritionTracker.Core.Models;

public class WeightObservation
{
    public int ObservationId { get; set; }
    public int UserId { get; set; }
    public DateTime ObservedAt { get; set; }  
    
    public decimal Weight { get; set; }

    // Percentages
    public decimal? BodyFatPercentage { get; set; }
    public decimal? TotalBodyWaterPercentage { get; set; }
    public decimal? MusclePercentage { get; set; }

    // Direct measurements
    public decimal? BoneWeightKg { get; set; }
    public int? BasalCalories { get; set; }
    public decimal? BMI { get; set; }

    public string? Notes { get; set; }
    
    // Navigation property
    public User User { get; set; } = null!;

    // Calculated properties (not stored in DB)
    public decimal BodyFatKg => BodyFatPercentage.HasValue ? (Weight * BodyFatPercentage.Value / 100) : 0;
    public decimal TotalBodyWaterKg => TotalBodyWaterPercentage.HasValue ? (Weight * TotalBodyWaterPercentage.Value / 100) : 0;
    public decimal MuscleKg => MusclePercentage.HasValue ? (Weight * MusclePercentage.Value / 100) : 0;

}