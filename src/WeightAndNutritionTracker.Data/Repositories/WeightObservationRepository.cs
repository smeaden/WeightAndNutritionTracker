using Microsoft.EntityFrameworkCore;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.Data.Context;

namespace WeightAndNutritionTracker.Data.Repositories;

public class WeightObservationRepository : RepositoryBase<WeightObservation>, IWeightObservationRepository
{
    public WeightObservationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<WeightObservation>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.ObservedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<WeightObservation>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(w => w.UserId == userId && w.ObservedAt >= startDate && w.ObservedAt <= endDate)
            .OrderBy(w => w.ObservedAt)
            .ToListAsync();
    }
}