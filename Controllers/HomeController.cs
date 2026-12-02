using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
}
