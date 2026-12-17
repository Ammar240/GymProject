using Gym.Contexts;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers;

public class PlansController : Controller
{

    private readonly IPlanRepository planRepository = new PlanRepository();

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        // using GymDbContext context = new GymDbContext();

        // var plans = await context.Plans.ToListAsync();

        var plans = await planRepository.GetAllAsync(ct);
        return View(plans);
    }

}
