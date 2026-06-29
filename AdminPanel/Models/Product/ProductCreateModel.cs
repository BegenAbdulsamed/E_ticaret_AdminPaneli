using Google.Cloud.Firestore;

namespace AdminPanel.Models;

public class ProductCreateModel
{
    public string? Id {get;set;}

    [FirestoreProperty("addWhen")]
    public Timestamp? OlusturulmaZamani { get; set; }

    [FirestoreProperty("category")]
    public string? Kategori { get; set; }

    [FirestoreProperty("description")]
    public string? Aciklama { get; set; }

    public IFormFile Resim { get; set; } = null!;

    [FirestoreProperty("ozellikler")]
    public Dictionary<string,string> Ozellikler { get; set; } = new();

    [FirestoreProperty("price")]
    public int Fiyat { get; set; }

    [FirestoreProperty("rating")]
    public int Rating { get; set; } = 0;

    [FirestoreProperty("stock")]
    public string? StokDurumu { get; set; }

    [FirestoreProperty("urun_adi")]
    public string? UrunAdi { get; set; }

    [FirestoreProperty("urun_id")]
    public string? UrunId { get; set; }

    [FirestoreProperty("yorum_sayisi")]
    public string? YorumSayisi { get; set; }
}