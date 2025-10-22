using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;
using System.Threading.Tasks;
using BusinessObjects.Models;

public class AuthController : Controller
{
    private readonly IAccountService _service;

    // Mặc định admin account
    private const string AdminEmail = "admin@FUNewsManagementSystem.org";
    private const string AdminPassword = "@@abc123@@";

    public AuthController(IAccountService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = await _service.AuthenticateAsync(email, password);
        if (user == null)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View();
        }

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.AccountName),
        new Claim(ClaimTypes.Email, user.AccountEmail),
        new Claim(ClaimTypes.Role, user.AccountRole switch
            {
                1 => "Admin",
                2 => "Staff",
                3 => "Lecturer",
                _ => "Unknown"
            })
    };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return user.AccountRole switch
        {
            1 => RedirectToAction("Index", "SystemAccounts"), // Admin
            2 => RedirectToAction("Index", "Categories"),     // Staff
            3 => RedirectToAction("Index", "NewsArticles"),   // Lecturer
            _ => RedirectToAction("Login")
        };
    }


    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
