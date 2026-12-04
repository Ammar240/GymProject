using Gym.Entities.Enums;

namespace Gym.Entities;

public class Member : GymUser
{
  
    // CreatedAt --> JoinDate
    public string? Photo { get; set; }

    public ICollection<MemberPlan> Plans { get; set; } = new HashSet<MemberPlan>();


}
