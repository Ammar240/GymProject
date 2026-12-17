using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym.Repositories.Classes;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;

    public PlanRepository(GymDbContext dbContext) // ask clr to inject object from GymDbContext
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbContext.Plans.AsNoTracking().ToListAsync();
    }
}
