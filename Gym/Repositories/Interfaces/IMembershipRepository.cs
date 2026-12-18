using Gym.Entities;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces;

public interface IMembershipRepository
{
    public Task<bool> AnyAsync(Expression<Func<MemberPlan, bool>> predicate, CancellationToken ct);
}
