using Google.Cloud.Firestore;

namespace AdminPanel.Models;

[FirestoreData]
public class FirebaseProductModel
{
    public string? Id { get; set; }

    [FirestoreProperty("urun_adi")]
    public string Ad { get; set; } = string.Empty;

    [FirestoreProperty("price")]
    public double Fiyat { get; set; }

    [FirestoreProperty("stock")]
    public int Stok { get; set; }

    [FirestoreProperty("category")]
    public string Kategori { get; set; } = string.Empty;

    [FirestoreProperty("image_path")]
    public string ImageUrl { get; set; } = string.Empty;

    [FirestoreProperty("description")]
    public string Aciklama { get; set; } = string.Empty;

    [FirestoreProperty("ozellikler")]
    public Dictionary<string, string> Ozellikler { get; set; } = new();

    [FirestoreProperty("addWhen")]
    public Timestamp? OlusutrmaTarihi { get; set; }

    public FirebaseProductModel()
    {
    }
}
public class ProductFeatureInputModel
{
    public string Key { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}