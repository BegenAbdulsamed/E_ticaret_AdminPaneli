using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Http;

namespace AdminPanel.Models;

[FirestoreData]
public class FirebaseCreateProductModel
{
    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir.")]
    [FirestoreProperty("urun_adi")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fiyat zorunludur.")]
    [Range(1, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    [FirestoreProperty("price")]
    public double Fiyat { get; set; }

    [Required(ErrorMessage = "Stok zorunludur.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz.")]
    [FirestoreProperty("stock")]
    public int Stok { get; set; }

    [Required(ErrorMessage = "Resim zorunludur.")]
    [NotMapped]
    public IFormFile? Resim { get; set; }

    [FirestoreProperty("image_path")]
    public string Image_path { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori zorunludur.")]
    [StringLength(100, ErrorMessage = "Kategori en fazla 100 karakter olabilir.")]
    [FirestoreProperty("category")]
    public string Kategori { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
    [FirestoreProperty("description")]
    public string Aciklama { get; set; } = string.Empty;

    public List<ProductFeatureInputModel> Ozellikler { get; set; } = new();

    [FirestoreProperty("urun_id")]
    public string UrunId { get; set; } = string.Empty;

    [FirestoreProperty("yorum_sayisi")]
    public int YorumSayisi { get; set; } = 0;

    [FirestoreProperty("rating")]
    public double Rating { get; set; } = 0.0;

    [FirestoreProperty("addWhen")]
    public Timestamp? OlusutrmaTarihi { get; set; } = Timestamp.GetCurrentTimestamp();
}