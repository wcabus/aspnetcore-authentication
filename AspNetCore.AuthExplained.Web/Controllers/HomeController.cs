using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspNetCore.AuthExplained.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace AspNetCore.AuthExplained.Web.Controllers;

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
    
    [Authorize]
    public IActionResult Secure()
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
            RedirectUri = "/Home/Secure"
        };
        
        return Challenge(props);
    }
    
    [AllowAnonymous]
    public IActionResult LoginWithEntraID()
    {
        var props = new AuthenticationProperties
        {
            RedirectUri = "/Home/Secure"
        };
        
        return Challenge(props, AuthenticationSchemes.EntraID);
    }
    
    [Authorize]
    public IActionResult Logout()
    {
        var props = new AuthenticationProperties
        {
            RedirectUri = "/"
        };
        
        // This is how you typically sign out of both the local cookie and the OIDC provider (if you only have a single one)
        return SignOut(props, AuthenticationSchemes.Cookies, AuthenticationSchemes.IdentityServer);
    }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    // [Authorize]
    // public async Task<IActionResult> DynamicLogout()
    // {
    //     var props = new AuthenticationProperties
    //     {
    //         RedirectUri = "/"
    //     };
    //     
    //     // Find out which external scheme was used when the user signed in
    //     var authResult = await HttpContext.AuthenticateAsync();
    //     var schemeUsed = authResult.Properties?.GetString(".AuthScheme");
    //     
    //     return string.IsNullOrEmpty(schemeUsed)
    //         ? SignOut(props, AuthenticationSchemes.Cookies)
    //         : SignOut(props, AuthenticationSchemes.Cookies, schemeUsed);
    // }
    
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
