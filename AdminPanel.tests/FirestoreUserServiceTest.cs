

using System.Threading.Tasks;
using Google.Cloud.Firestore;

namespace AdminPanel.Tests;

public class FirestoreUserServiceTest
{
    private readonly FirestoreDb _firestoredb;
    private readonly FirestoreUserService _service;
    public FirestoreUserServiceTest()
    {
        var credentialPath = Path.Combine(AppContext.BaseDirectory,"firebase-service-account.json");
        Environment.SetEnvironmentVariable(
            "GOOGLE_APPLICATION_CREDENTIALS",
            credentialPath
        );
        _firestoredb = FirestoreDb.Create("egitim-799fb");
        _service = new FirestoreUserService(_firestoredb);
    }
    [Fact]
    public async Task GetUserr_EgerkiKullanıcıMevcutsaveFirestoreBagliysa()
    {
        var result = await _service.GetOrdersAsync();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result , user =>
        {
            Assert.False(string.IsNullOrWhiteSpace(user.Id));
            Assert.False(string.IsNullOrWhiteSpace(user.Adsoyad));
            Assert.False(string.IsNullOrWhiteSpace(user.Email));
            Assert.False(string.IsNullOrWhiteSpace(user.Soyad));
            Assert.False(string.IsNullOrWhiteSpace(user.Telefon));
            Assert.False(user.KayitOlmaTarihi > Timestamp.FromDateTime(DateTime.UtcNow));
        });
    }
}