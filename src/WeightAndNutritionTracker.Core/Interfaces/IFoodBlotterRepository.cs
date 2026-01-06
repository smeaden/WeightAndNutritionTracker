using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.Core.DTOs;

namespace WeightAndNutritionTracker.Core.Interfaces;

public interface IFoodBlotterRepository : IRepository<BlotterEntry>
{
    Task<IEnumerable<BlotterEntry>> GetByUserIdAndDateAsync(int userId, DateTime date);
    Task<DailyBlotterSummary> GetDailySummaryAsync(int userId, DateTime date);
    Task<IEnumerable<BlotterEntry>> CopyDayAsync(int userId, DateTime sourceDate, DateTime targetDate);
}