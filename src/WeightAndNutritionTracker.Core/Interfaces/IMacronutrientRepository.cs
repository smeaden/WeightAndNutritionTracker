using WeightAndNutritionTracker.Core.Models;

namespace WeightAndNutritionTracker.Core.Interfaces;

public interface IMacronutrientRepository : IRepository<MacronutrientData>
{
    Task<MacronutrientData?> GetByFoodNameAsync(string foodName);
    Task<IEnumerable<MacronutrientData>> SearchByNameAsync(string searchTerm);
}