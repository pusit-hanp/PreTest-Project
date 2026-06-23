using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PreTest.Models;

namespace PreTest.Controllers;

public class HomeController : Controller
{
  public IActionResult Register()
        {
            return View();
        }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
