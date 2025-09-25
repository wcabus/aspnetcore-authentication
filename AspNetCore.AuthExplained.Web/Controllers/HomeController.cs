using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspNetCore.AuthExplained.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace AspNetCore.AuthExplained.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    [AllowAnonymous]
    public IActionResult Index()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult Login()
    {
        var props = new AuthenticationProperties
        {
            RedirectUri = "/"
        };
        
        return Challenge(props);
    }
    
    public IActionResult Logout()
    {
        var props = new AuthenticationProperties
        {
            RedirectUri = "/"
        };
        
        return SignOut(props, "use-cookies", "use-oidc");
    }
    
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
