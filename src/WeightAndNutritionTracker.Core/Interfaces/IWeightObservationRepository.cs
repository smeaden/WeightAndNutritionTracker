using WeightAndNutritionTracker.Core.Models;

namespace WeightAndNutritionTracker.Core.Interfaces;

public interface IWeightObservationRepository : IRepository<WeightObservation>
{
    Task<IEnumerable<WeightObservation>> GetByUserIdAsync(int userId);
    Task<IEnumerable<WeightObservation>> GetByUserIdAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
}