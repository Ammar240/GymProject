using Gym.Entities;

namespace Gym.Repositories.Interfaces;

public interface IPlanRepository
{
     Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
}
