using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Officer.Web.Models;

namespace Officer.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, [FromServices] ApiClient api)
    {
        var response = await api.Http.PostAsJsonAsync("api/officers/login", new { username = email, password });
        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = (int)response.StatusCode == 403
                ? "Your account is suspended" : "Wrong email or password";
            return View();
        }

        var login = (await response.Content.ReadFromJsonAsync<LoginDto>())!;
        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, login.FullName), new Claim("token", login.Token) },
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }
}
