using Gym.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers;

public class PlansController: Controller
{
 
    public async Task<IActionResult> Index()
    {
        using GymDbContext context = new GymDbContext();
        var plans = await context.Plans.ToListAsync();
        return View(plans);
    }

}
