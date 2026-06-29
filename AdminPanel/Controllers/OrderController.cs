using System.Threading.Tasks;
using AdminPanel.Data;
using AdminPanel.Filters;
using System.Net.Http.Json;
using AdminPanel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Headers;
using Google.Protobuf.WellKnownTypes;

namespace AdminPanel.Controllers;
public class OrderController : Controller
{
     private readonly IHttpClientFactory _httpClientFactory;

    public OrderController(IHttpClientFactory h)
    {
        _httpClientFactory = h;
    }
    [AdminSessionAuthorize]
    public async Task<IActionResult> Detail(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }
        var client = CreateAuthorizedClient();
        var order = await client.GetAsync($"api/orders/{id}");
        if (order == null)
        {
            return RedirectToAction("Index");
        }
        var apiresponse = await order.Content.ReadFromJsonAsync<ApiResponseModel<OrderDetailModel>>();
        TempData["Message"] = apiresponse?.Message ?? "Başarılı";
        TempData["MessageType"] = "success";
        var model = apiresponse?.Data ?? new OrderDetailModel();
        return View(model);
    }
    [HttpPost]
    [AdminSessionAuthorize]
    public async Task<IActionResult> Edit(int? id, OrderDetailModel model)
    {
        if (id == null || model == null)
        {
            return RedirectToAction("Index");
        }
        var client = CreateAuthorizedClient();
        var response = await client.PutAsJsonAsync($"api/orders/{id}",model);
        if (!response.IsSuccessStatusCode)
        { var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"API STATUS: {(int)response.StatusCode}");
            Console.WriteLine($"API ERROR: {error}");
            TempData["Message"] = "Sipariş Güncellenemedi.";
            TempData["MessageType"] = "error";
            return RedirectToAction("Detail");
        }
        TempData["Message"] = "Sipariş Başarıyla Güncellendi.";
        TempData["MessageType"] = "success";
        return RedirectToAction("Detail",new{id});

    }
    [AdminSessionAuthorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }
        var client = CreateAuthorizedClient();
        var model = await client.GetFromJsonAsync<OrderDetailModel>($"api/orders/{id}"); 
        if(model == null)
        {
            return RedirectToAction("Index");
        }
        return View(model);
    }
    [HttpPost]
    [AdminSessionAuthorize]
    public async Task<IActionResult> DeleteConfirm(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }
        var client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"api/orders/{id}");
       if (!response.IsSuccessStatusCode)
        {
            TempData["Message"] = "Sipariş silinemedi.";
            TempData["MessageType"] = "error";

            return RedirectToAction("Delete", new { id });
        }

        TempData["Message"] = "Sipariş silindi.";
        TempData["MessageType"] = "success";

        return RedirectToAction("Index");
    }
    [AdminSessionAuthorize]
    public async Task<IActionResult> Index(string? arama, string? durum, string? siralama,int page=1)
    {
        var client = CreateAuthorizedClient();

        var queryParams = new List<string>();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            queryParams.Add($"arama={Uri.EscapeDataString(arama)}");
        }

        if (!string.IsNullOrWhiteSpace(durum))
        {
            queryParams.Add($"durum={Uri.EscapeDataString(durum)}");
        }

        if (!string.IsNullOrWhiteSpace(siralama))
        {
            queryParams.Add($"siralama={Uri.EscapeDataString(siralama)}");
        }

        queryParams.Add($"page={page}");
        var queryString = string.Join("&",queryParams);
        var response = await client.GetAsync($"api/orders?{queryString}");
        if (!response.IsSuccessStatusCode)
        {
            return View(new OrderGetModel());
        }
        var model = await response.Content.ReadFromJsonAsync<OrderGetModel>();
        if(model == null)
        {
            return View(new OrderGetModel());
        }
        model.StatusList = new SelectList(
        new List<SelectListItem>
        {
            new SelectListItem { Value = "", Text = "Tüm Durumlar" },
            new SelectListItem { Value = "Beklemede", Text = "Beklemede" },
            new SelectListItem { Value = "Onaylandı", Text = "Onaylandı" },
            new SelectListItem { Value = "Kargoda", Text = "Kargoda" },
            new SelectListItem { Value = "Teslim Edildi", Text = "Teslim Edildi" }
        },
        "Value",
        "Text",
        durum
        );

        model.SortList = new SelectList(
            new List<SelectListItem>
            {
                new SelectListItem { Value = "newest", Text = "En Yeni" },
                new SelectListItem { Value = "oldest", Text = "En Eski" },
                new SelectListItem { Value = "price_asc", Text = "Tutar Artan" },
                new SelectListItem { Value = "price_desc", Text = "Tutar Azalan" }
            },
            "Value",
            "Text",
            string.IsNullOrWhiteSpace(siralama) ? "newest" : siralama
        );
        return View(model);
    }
    private HttpClient CreateAuthorizedClient()
    {
        var client = _httpClientFactory.CreateClient("ShopierApi");
        var token = HttpContext.Session.GetString("ApiToken");
        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",token);
        }
        return client;
    }
}