using Microsoft.EntityFrameworkCore;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.Data.Context;

namespace WeightAndNutritionTracker.Data.Repositories;

public class MacronutrientRepository : RepositoryBase<MacronutrientData>, IMacronutrientRepository
{
    public MacronutrientRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<MacronutrientData?> GetByFoodNameAsync(string foodName)
    {
        return await _dbSet
            .FirstOrDefaultAsync(m => m.FoodName == foodName);
    }

    public async Task<IEnumerable<MacronutrientData>> SearchByNameAsync(string searchTerm)
    {
        return await _dbSet
            .Where(m => m.FoodName.Contains(searchTerm))
            .OrderBy(m => m.FoodName)
            .ToListAsync();
    }
}