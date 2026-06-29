using AdminPanel.Data;
using AdminPanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _http;

    public AccountController(IHttpClientFactory h)
    {
        _http = h;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = _http.CreateClient("ShopierApi");
        var response = await client.PostAsJsonAsync("api/auth/login",new {Email=model.Email,Password=model.Password});
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Email veya şifre hatalı.");
            return View(model);
        }
        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseModel>();
        if (loginResponse == null || string.IsNullOrWhiteSpace(loginResponse.Token))
        {
            ModelState.AddModelError("", "Giriş işlemi başarısız.");
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }
        HttpContext.Session.SetString("ApiToken",loginResponse.Token);
        HttpContext.Session.SetString("AdminEmail",loginResponse.Email);
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        TempData["Message"] = "Giriş Başarılı.";
        TempData["MessageType"] = "success";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}