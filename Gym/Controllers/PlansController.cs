using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers;

public class PlansController : Controller
{

    private readonly IPlanRepository _planRepository;  // slove it by Dependency injection
    private readonly IMembershipRepository _membershipRepository;

    public PlansController(IPlanRepository planReopsitory, IMembershipRepository membershipRepository) // Ask CLR to inject object form class that implements IPlanRepository at run time --> DI
    {
        _planRepository = planReopsitory;
        _membershipRepository = membershipRepository;
    }


    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {

        var plan = await _planRepository.GetByIdAsync(id, ct);
        
        if(plan is null || !plan.IsActive)
        {
            //Show Error Message
            return RedirectToAction(nameof(Index));
        }

        var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

        if (flag)
        {
            // show Error message
            return RedirectToAction(nameof(Index));
        }

        return View(plan);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Plan plan, CancellationToken ct)
    {

        var planFromDb = await _planRepository.GetByIdAsync(plan.Id, ct);

        if (planFromDb is null || !planFromDb.IsActive)
        {
            //Show Error Message
            return RedirectToAction(nameof(Index));
        }

        var flag = await _membershipRepository.AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct);

        if (flag)
        {
            // show Error message
            return RedirectToAction(nameof(Index));
        }

        //Apply update

        planFromDb.Price = plan.Price;
        planFromDb.DurationDays = plan.DurationDays;
        planFromDb.Descirption = plan.Descirption;

        planFromDb.UpdatedAt = DateTime.Now;

        // Save changes
        var result = await _planRepository.UpdateAsync(ct);

        if(result > 0)
        {
            // Success message
            return RedirectToAction(nameof(Index));

        }

        ModelState.AddModelError(string.Empty, "Failed To Edit Plan!");

        return View(plan);
    }
}