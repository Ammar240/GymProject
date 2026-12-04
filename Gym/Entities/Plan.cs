namespace Gym.Entities;

public class Plan : BaseEntity<int>
{

    public string Name { get; set; }
    public string Descirption { get; set; }
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }

    public ICollection<MemberPlan> Members { get; set; } = new HashSet<MemberPlan>();
}
