using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers;

public class PlansController: Controller
{
    public IActionResult Test()
    {
        return View(); // Razor page
    }

}
