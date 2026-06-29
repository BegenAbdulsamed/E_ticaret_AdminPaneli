using Google.Cloud.Firestore;

namespace AdminPanel.Models;

[FirestoreData]
public class UserFirebaseModel
{
    public UserFirebaseModel()
    {
    }
    public string? Id { get; set; }
    
    [FirestoreProperty("name")]
    public string? Adsoyad { get; set; }
    [FirestoreProperty("email")]
    public string? Email { get; set; }
    
    [FirestoreProperty("phone")]
    public string? Telefon { get; set; } 

    [FirestoreProperty("surname")]
    public string? Soyad { get; set; }

    [FirestoreProperty("createdAt")]
    public Timestamp? KayitOlmaTarihi { get; set; }

}