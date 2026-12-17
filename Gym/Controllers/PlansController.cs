using Gym.Contexts;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers;

public class PlansController : Controller
{

    private readonly IPlanRepository _planRepository;  // slove it by Dependency injection

    public PlansController(IPlanRepository planReopsitory) // Ask CLR to inject object form class that implements IPlanRepository at run time --> DI
    {
        _planRepository = planReopsitory;
    }


    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return View(plans);
    }

}