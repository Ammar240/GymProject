using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.ViewModels;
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

        var plansViewModel = plans.Select(P => new PlanViewModel()
        {
            Id = P.Id,
            Name = P.Name,
            Description = P.Descirption,
            DurationDays = P.DurationDays,
            Price = P.Price,
            IsActive = P.IsActive
        });
        return View(plansViewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {

        var plan = await _planRepository.GetByIdAsync(id, ct);

        if (plan is null || !plan.IsActive)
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

        // Plan --> castin --> EditPlanViewModel
        // Mappin

        var planViewModel = new EditPlanViewModel()
        {
            Name = plan.Name,
            Description = plan.Descirption,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

        return View(planViewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
    {
        //check data
        if (!ModelState.IsValid) return View(plan);

        var planFromDb = await _planRepository.GetByIdAsync(id, ct);

        if (planFromDb is null || !planFromDb.IsActive)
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

        //Apply update

        planFromDb.Price = plan.Price;
        planFromDb.DurationDays = plan.DurationDays;
        planFromDb.Descirption = plan.Description;

        planFromDb.UpdatedAt = DateTime.Now;

        // Save changes
        var result = await _planRepository.UpdateAsync(ct);

        if (result > 0)
        {
            // Success message
            return RedirectToAction(nameof(Index));

        }

        ModelState.AddModelError(string.Empty, "Failed To Edit Plan!");



        return View(plan);
    }
}