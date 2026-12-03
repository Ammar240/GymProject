namespace Gym.Entities;

public class Session : BaseEntity<int>
{
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
