using System.Text.Json;
using System.Threading.Tasks;
using AdminPanel.Filters;
using AdminPanel.Models;
using AdminPanel.Services;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AdminPanel.Controllers;

[AdminSessionAuthorize]
public class ProductController : Controller
{
    private readonly FirestoreProductService _service;
    private readonly IHttpClientFactory _http;
    public ProductController(FirestoreProductService s,IHttpClientFactory h)
    {
        _service = s;
        _http = h;
    }
    public async Task<IActionResult> Index()
    {
        var products = await _service.GetProductsAsync();
        return View(products);
    }
    [HttpGet]
    public IActionResult Create()
    {
        var model = new FirebaseCreateProductModel
        {
            YorumSayisi = 0,
            Ozellikler = new List<ProductFeatureInputModel>(),
            OlusutrmaTarihi = Timestamp.GetCurrentTimestamp()
        };
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FirebaseCreateProductModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Message"] = "Lütfen alanları eksiksiz doldurunuz.";
            TempData["MessageType"] = "error";
            return View(model);
        }

        if (model.Resim == null || model.Resim.Length == 0)
        {
            ModelState.AddModelError("Resim", "Lütfen resim ekleyin.");
            return View(model);
        }

        var uzantilar = new[] { ".jpg", ".png", ".jpeg", ".webp" };
        var uzanti = Path.GetExtension(model.Resim.FileName).ToLowerInvariant();

        if (!uzantilar.Contains(uzanti))
        {
            ModelState.AddModelError("Resim", "Sadece jpg, jpeg, png veya webp yükleyebilirsiniz.");
            return View(model);
        }

        string imagePath;

        try
        {
            var client = _http.CreateClient("ShopierApi");

            using var formData = new MultipartFormDataContent();

            formData.Add(
                new StringContent(model.Ad.Trim()),
                "UrunAdi"
            );

            await using var stream = model.Resim.OpenReadStream();

            using var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(model.Resim.ContentType);

            formData.Add(
                fileContent,
                "Image",
                model.Resim.FileName
            );

            var response = await client.PostAsync("api/products/image", formData);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    "Resim",
                    $"Resim API'ye yüklenemedi. API hata kodu: {(int)response.StatusCode} - {errorContent}"
                );

                return View(model);
            }

            var json = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty("imagePath", out var imagePathElement))
            {
                ModelState.AddModelError("Resim", "API imagePath değeri döndürmedi.");
                return View(model);
            }

            imagePath = imagePathElement.GetString() ?? "";

            if (string.IsNullOrWhiteSpace(imagePath))
            {
                ModelState.AddModelError("Resim", "API boş imagePath döndürdü.");
                return View(model);
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("Resim", $"Resim yükleme sırasında hata oluştu: {ex.Message}");
            return View(model);
        }

        var ozelliklerMap = model.Ozellikler != null
            ? model.Ozellikler
                .Where(i => !string.IsNullOrWhiteSpace(i.Key))
                .GroupBy(i => i.Key.Trim())
                .ToDictionary(
                    g => g.Key,
                    g => g.Last().Value?.Trim() ?? ""
                )
            : new Dictionary<string, string>();

        var productId = string.IsNullOrWhiteSpace(model.UrunId)
            ? Guid.NewGuid().ToString()
            : model.UrunId.Trim();

        await _service.AddProductAsync(productId, new Dictionary<string, object>
        {
            { "urun_adi", model.Ad.Trim() },
            { "price", model.Fiyat },
            { "stock", model.Stok },
            { "category", model.Kategori.Trim() },
            { "description", model.Aciklama.Trim() },
            { "ozellikler", ozelliklerMap },
            { "urun_id", productId },
            { "yorum_sayisi", 0 },
            { "image_path", imagePath },
            { "rating", 0.0 },
            { "addWhen", Timestamp.GetCurrentTimestamp() }
        });

        TempData["Message"] = "Ürün başarıyla oluşturuldu.";
        TempData["MessageType"] = "success";

        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Delete(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return RedirectToAction("Detail");
        }
        var model = await _service.GetProductWithId(id);
        if(model == null)
        {
            return RedirectToAction("Detail");
        }
        return View(model);
    }
    public async Task<IActionResult> DeleteConfirm(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            TempData["Message"] = "İd Yok !.";
            TempData["MessageType"] = "error";
            return RedirectToAction("Detail");
        }
        await _service.DeleteProductAsync(id);
        TempData["Message"] = "Ürün Başarıyla Silindi.";
        TempData["MessageType"] = "success";
        return RedirectToAction("Detail");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? id, ProductDetailEditViewModel model)
    {
        if (string.IsNullOrEmpty(id))
        {
            TempData["Message"] = "İd Yok !.";
            TempData["MessageType"] = "error";
            return RedirectToAction("Index");
        }

        var ozelliklerMap = model.Ozellikler != null
            ? model.Ozellikler
                .Where(i => !string.IsNullOrWhiteSpace(i.Key))
                .GroupBy(i => i.Key.Trim())
                .ToDictionary(
                    g => g.Key,
                    g => g.Last().Value?.Trim() ?? ""
                )
            : new Dictionary<string, string>();

        await _service.UpdateProductAsync(id, new Dictionary<string, object>
        {
            { "urun_adi", model.Ad.Trim() },
            { "price", model.Fiyat },
            { "stock", model.Stok },
            { "category", model.Kategori.Trim() },
            { "description", model.Aciklama.Trim() },
            { "ozellikler", ozelliklerMap }
        });
        TempData["Message"] = "Ürün Başarıyla Güncellendi.";
        TempData["MessageType"] = "success";
        return RedirectToAction("Detail", new { id = id });
    }
    public async Task<IActionResult> Detail(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return RedirectToAction("Index");
        }

        var entity = await _service.GetProductWithId(id);

        if (entity == null)
        {
            return RedirectToAction("Index");
        }

        var model = new ProductDetailEditViewModel
        {
            Id = entity.Id ?? "",
            Ad = entity.Ad,
            Fiyat = entity.Fiyat,
            Stok = entity.Stok,
            Kategori = entity.Kategori,
            Aciklama = entity.Aciklama,

            Ozellikler = entity.Ozellikler != null
                ? entity.Ozellikler.Select(x => new ProductFeatureInputModel
                {
                    Key = x.Key,
                    Value = x.Value
                }).ToList()
                : new List<ProductFeatureInputModel>()
        };

        return View(model);
    }
}