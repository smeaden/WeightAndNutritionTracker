using Microsoft.EntityFrameworkCore;
using WeightAndNutritionTracker.Core.Models;
using WeightAndNutritionTracker.Data.Context;

namespace WeightAndNutritionTracker.Data.Repositories;

public class UserRepository : RepositoryBase<User>
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Username == username);
    }
}