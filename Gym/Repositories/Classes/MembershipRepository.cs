using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes;

public class MembershipRepository : IMembershipRepository
{
    private readonly GymDbContext _dbContext;
    public MembershipRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<bool> AnyAsync(Expression<Func<MemberPlan, bool>> predicate, CancellationToken ct)
    {
        return await _dbContext.Memberships.AnyAsync(predicate, ct);
    }
}
