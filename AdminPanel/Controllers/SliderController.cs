using System.Text.Json;
using System.Threading.Tasks;
using AdminPanel.Models;
using AdminPanel.Services;
using Google.Cloud.Firestore.V1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers;

public class SliderController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public SliderController(IHttpClientFactory h)
    {
        _httpClientFactory = h;
    }
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("ShopierApi");
        var response = await client.GetAsync("api/sliders");
        if (!response.IsSuccessStatusCode)
    {
        TempData["Error"] = "Slider listesi alınamadı.";
        return View(new List<SliderApiModel>());
    }

    var jsonData = await response.Content.ReadAsStringAsync();

    var sliders = JsonSerializer.Deserialize<List<SliderApiModel>>(
        jsonData,
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }
    );
    return View(sliders ?? new List<SliderApiModel>());
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> CreateAsync(SliderModel model)
    {
        
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Index","Home");
        }
        if(model.Resim == null || model.Resim.Length == 0)
        {
            ModelState.AddModelError("Resim","Lütfen Resim Ekleyin");
            return View(model);
        }
        var Uzantilar = new []{".jpg",".png",".jpeg",".webp"};
        var Uzanti = Path.GetExtension(model.Resim.FileName).ToLower();
        if (!Uzantilar.Contains(Uzanti))
        {
            ModelState.AddModelError("Image", "Sadece jpg, jpeg, png veya webp yükleyebilirsiniz.");
            return View(model);
        }
        try
        {
            var client = _httpClientFactory.CreateClient("ShopierApi");

            using var formData = new MultipartFormDataContent();

            formData.Add(
                new StringContent(model.Title ?? string.Empty),
                "Title"
            );

            formData.Add(
                new StringContent(Uzanti),
                "Extension"
            );

            using var stream = model.Resim.OpenReadStream();

            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(model.Resim.ContentType);

            formData.Add(
                fileContent,
                "Image",
                model.Resim.FileName
            );

            var response = await client.PostAsync("api/sliders/create", formData);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    "",
                    $"Slider eklenemedi. API hata kodu: {(int)response.StatusCode} - {errorContent}"
                );

                return View(model);
            }

            TempData["Success"] = "Slider başarıyla eklendi.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Slider eklenirken hata oluştu: {ex.Message}");
            return View(model);
        }

    }
}