using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCore.AuthExplained.Web.Controllers;

/// <summary>
/// Demo 1: a local login page for the cookie authentication handler.
/// DEMO ONLY: the "password check" is username == password. Never do this for real.
/// </summary>
[AllowAnonymous]
public class AccountController : Controller
{
    // Reached via the cookie handler's Challenge: 302 to LoginPath?ReturnUrl=...
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(username) || username != password)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Error"] = "Invalid credentials (hint: password == username).";
            return View();
        }

        // 1. Build the identity. The authenticationType makes IsAuthenticated == true.
        var claims = new List<Claim>
        {
            new("sub", username),
            new("name", username),
        };
        if (username == "admin")
        {
            claims.Add(new Claim("role", "admin"));
        }

        var identity = new ClaimsIdentity(claims, authenticationType: "pwd", nameType: "name", roleType: "role");
        var principal = new ClaimsPrincipal(identity);

        // 2. SignIn: the cookie handler turns the principal into an encrypted cookie (Set-Cookie).
        var props = new AuthenticationProperties
        {
            RedirectUri = Url.IsLocalUrl(returnUrl) ? returnUrl : "/Home/Secure",
        };

        await HttpContext.SignInAsync(AuthenticationSchemes.Cookies, principal, props);

        // The cookie handler already wrote the 302 to RedirectUri; nothing left to do here.
        return new EmptyResult();
    }

    // Reached via the cookie handler's Forbid: 302 to AccessDeniedPath?ReturnUrl=...
    [HttpGet]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // Local sign out only: no identity provider involved.
    [HttpGet]
    public IActionResult Logout()
        => SignOut(new AuthenticationProperties { RedirectUri = "/" }, AuthenticationSchemes.Cookies);
}
