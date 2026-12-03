namespace Gym.Entities;

public class BaseEntity<TKey>
{
    public TKey Id { get; set; }
    public DateTime CratedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
