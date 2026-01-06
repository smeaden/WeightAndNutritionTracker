namespace WeightAndNutritionTracker.Core.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    
    // Navigation properties
    public ICollection<WeightObservation> WeightObservations { get; set; } = new List<WeightObservation>();
    public ICollection<BlotterEntry> BlotterEntries { get; set; } = new List<BlotterEntry>();
}