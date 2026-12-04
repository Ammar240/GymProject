using System.Security.Principal;

namespace Gym.Entities;

public class MemberPlan : BaseEntity<int>
{
    
    public int PlanId { get; set; }
    public Plan Plan { get; set; }
    public int MemberId { get; set; }

    public Member Member { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status => StartDate > DateTime.Now ? "Upcoming"
                          : EndDate > DateTime.Now ? "Active"
                          : "Expired";
}
