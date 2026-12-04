using Gym.Entities.Enums;

namespace Gym.Entities;

public class Trainer : GymUser
{
    // CreatedAt --> HireDate 
    public Speciality  Speciality { get; set; }

    
    public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
}
