using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AdminPanel.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using AdminPanel.Filters;
using System.Net.Http.Headers;

namespace AdminPanel.Controllers;
[AdminSessionAuthorize]
public class HomeController : Controller
{
     private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory h)
    {
        _httpClientFactory = h;
    }
    public async Task<IActionResult> Index()
    {
        var token = HttpContext.Session.GetString("ApiToken");
        if (string.IsNullOrWhiteSpace(token))
        {
             return RedirectToAction("Login", "Account", new
            {
                returnUrl = Request.Path + Request.QueryString
            });
        }
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync("api/dashboard");
        if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account", new
            {
                returnUrl = Request.Path + Request.QueryString
            });
        }
        var apiresult = await response.Content.ReadFromJsonAsync<ApiResponseModel<HomeOrderGetModel>>();
        if (!response.IsSuccessStatusCode)
        {
            TempData["Message"] = apiresult?.Message ?? "Dashboard verileri alınamadı.";
            TempData["MessageType"] = "error";

            return View(new HomeOrderGetModel());
        }
        var model = apiresult?.Data ?? new HomeOrderGetModel();
        TempData["Message"] = apiresult?.Message ?? "Başarılı";
        return View(model); 
    }
    private HttpClient CreateAuthorizedClient()
{
    var client = _httpClientFactory.CreateClient("ShopierApi");

    var token = HttpContext.Session.GetString("ApiToken");

    if (!string.IsNullOrWhiteSpace(token))
    {
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
    Console.WriteLine("AUTH HEADER: " + client.DefaultRequestHeaders.Authorization);

    return client;
}
}
