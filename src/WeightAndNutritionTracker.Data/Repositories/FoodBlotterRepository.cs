using Microsoft.EntityFrameworkCore;
using WeightAndNutritionTracker.Core.DTOs;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.Data.Context;

namespace WeightAndNutritionTracker.Data.Repositories;

public class FoodBlotterRepository : RepositoryBase<BlotterEntry>, IFoodBlotterRepository
{
    public FoodBlotterRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<BlotterEntry>> GetByUserIdAndDateAsync(int userId, DateTime date)
    {
        var dateOnly = date.Date;
        return await _dbSet
            .Include(b => b.FoodItem)
            .Where(b => b.UserId == userId && b.Date.Date == dateOnly)
            .OrderBy(b => b.SortOrder)
            .ToListAsync();
    }

    public async Task<DailyBlotterSummary> GetDailySummaryAsync(int userId, DateTime date)
    {
        var dateOnly = date.Date;
        var entries = await GetByUserIdAndDateAsync(userId, dateOnly);

        return new DailyBlotterSummary
        {
            Date = dateOnly,
            TotalCalories = entries.Sum(e => e.CalculatedCalories),
            TotalFat = entries.Sum(e => e.CalculatedFat),
            TotalSaturatedFat = entries.Sum(e => e.CalculatedSaturatedFat),
            TotalCarbs = entries.Sum(e => e.CalculatedCarbs),
            TotalSugar = entries.Sum(e => e.CalculatedSugar),
            TotalProtein = entries.Sum(e => e.CalculatedProtein),
            TotalSalt = entries.Sum(e => e.CalculatedSalt),
            TotalFibre = entries.Sum(e => e.CalculatedFibre),
            TotalFruitVeg   = entries.Sum(e => e.CalculatedFruitVeg),
            TotalAlcoholMl = entries.Sum(e => e.CalculatedAlcoholMl)  
        };
    }

    public async Task<IEnumerable<BlotterEntry>> CopyDayAsync(int userId, DateTime sourceDate, DateTime targetDate)
    {
        var sourceEntries = await GetByUserIdAndDateAsync(userId, sourceDate.Date);
        var copiedEntries = new List<BlotterEntry>();

        foreach (var source in sourceEntries)
        {
            var copied = new BlotterEntry
            {
                UserId = userId,
                Date = targetDate.Date,
                FoodItemId = source.FoodItemId,
                AmountGrams = source.AmountGrams,
                SortOrder = source.SortOrder,
                ShowDividerAfter = source.ShowDividerAfter
            };

            await _dbSet.AddAsync(copied);
            copiedEntries.Add(copied);
        }

        await _context.SaveChangesAsync();
        return copiedEntries;
    }
}