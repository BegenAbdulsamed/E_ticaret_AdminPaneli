using System.Threading.Tasks;
using AdminPanel.Services;
using Google.Api;
using Google.Cloud.Firestore;
namespace AdminPanel.Tests;

public class FirestoreProductServiceTest
{
     private readonly FirestoreDb _firestoreDb;
    private readonly FirestoreProductService _service;
    public FirestoreProductServiceTest()
    {
        var credentialPath = Path.Combine(AppContext.BaseDirectory,"firebase-service-account.json");
        Environment.SetEnvironmentVariable(
            "GOOGLE_APPLICATION_CREDENTIALS",
            credentialPath
        );
        _firestoreDb = FirestoreDb.Create("egitim-799fb");
        _service = new FirestoreProductService(_firestoreDb);
    }
    private Dictionary<string,object> CreateTestProductModel(string TestAdi)
    {
        return new Dictionary<string, object>
        {
            {"ad",TestAdi},
            {"aciklama","rastgele bir aciklama"},
            {"fiyat",100.0},
            {"stok",10},
            {"Ol_tarihi",Timestamp.FromDateTime(DateTime.UtcNow)},
            {"TestData",true}
        };
    } 
    [Fact]
    public async Task UrunleriFirebasedenBaglantiVarsaGetirenTest()
    {
        var result = await _service.GetProductsAsync();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result,Urun =>
        {
            Assert.False(string.IsNullOrWhiteSpace(Urun.Ad));
            Assert.True(Urun.Fiyat>0);
            Assert.True(Urun.Stok>=0);
            Assert.False(Urun.OlusutrmaTarihi > Timestamp.FromDateTime(DateTime.UtcNow));
        });
    }
    [Fact]
    public async Task BenzersinIdileUrunuVarsaDbdenGetir()
    {

        var productId = "kulaklikIdsi1";//getproducts da kullanılabilir ama kullanmamayi tercih ediyorum patlamaması adına
        var result = await _service.GetProductWithId(productId);
        Assert.NotNull(result);
        Assert.Equal(result.Id,productId);
        Assert.True(result.Fiyat>0);
        Assert.False(string.IsNullOrWhiteSpace(result.Ad));
    }
    [Fact]
    public async Task GecersizIdVerilirseNullDondur()
    {
        var p_id = "RastgeleBirId";
        var result = await _service.GetProductWithId(p_id);
        Assert.Null(result);
    }
    [Fact]
    public async Task AddProduct_ModelGelirseRastgeleIdileUrunEklemeli()
    {
       string p_id = $"test-add-product {Guid.NewGuid()}";
       var model = CreateTestProductModel("Test Add Product");

        try
        {
            await _service.AddProductAsync(p_id,model);
            var document = await _firestoreDb.Collection("urunler").Document(p_id).GetSnapshotAsync();
            Assert.True(document.Exists);
            var data = document.ToDictionary();
            Assert.Equal("Test Add Product",data["ad"]);
            Assert.Equal(100.0, Convert.ToDouble(data["fiyat"]));
            Assert.Equal(10, Convert.ToInt64(data["stok"]));
            Assert.Equal(true, data["TestData"]);
        }
        finally
        {
            await _firestoreDb.Collection("urunler").Document(p_id).DeleteAsync();
        }
    }
    [Fact]
    public async Task UpdateProduct_ModelGelirseUrunGuncellenmeli()
    {
        string p_id = $"test-update-product {Guid.NewGuid()}";
        var eskiUrun = CreateTestProductModel("Eski Urun Update Product");
        await _service.AddProductAsync(p_id,eskiUrun);
        var updateModel = new Dictionary<string, object>
        {
          {"ad","güncel urun adi"},
          {"fiyat",450.0}  
        };
        try
        {
            await _service.UpdateProductAsync(p_id,updateModel);
            var document = await _firestoreDb.Collection("urunler").Document(p_id).GetSnapshotAsync();
            Assert.True(document.Exists);
            var data = document.ToDictionary();
            Assert.Equal("güncel urun adi",data["ad"]);
            Assert.Equal(450,Convert.ToDouble(data["fiyat"]));
        }
        finally
        {
            await _firestoreDb.Collection("urunler").Document(p_id).DeleteAsync();
        }
    }
    [Fact]
    public async Task CreateProduct_GecerliModeldeUrunOlustur()
    {
       string p_ad = $"test-create-product {Guid.NewGuid()}";
       var model = CreateTestProductModel(p_ad);
       string? createProductId = null;
        try
        {
            await _service.CreateProductAsync(model);
            var querySnapshot = await _firestoreDb.Collection("urunler").WhereEqualTo("ad",p_ad).WhereEqualTo("TestData",true).GetSnapshotAsync();
            Assert.NotEmpty(querySnapshot.Documents);
            var document = querySnapshot.Documents.First();
            createProductId = document.Id;
            var data = document.ToDictionary();
            Assert.Equal(p_ad,data["ad"]);
            Assert.Equal(100L,Convert.ToDouble(data["fiyat"]));
            Assert.Equal(10L,Convert.ToInt64(data["stok"]));
            Assert.Equal(true,data["TestData"]);
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(createProductId))
            {
                await _firestoreDb.Collection("urunler").Document(createProductId).DeleteAsync();
            }
        }
    }
    [Fact]
    public async Task DeleteProduct_GecerliIdgelirseSil()
    {
        var p_id = $"test-delete-product {Guid.NewGuid()}";
        var model = CreateTestProductModel("Test Delete Product");
        await _service.AddProductAsync(p_id,model);
        var result = await _service.DeleteProductAsync(p_id);
        Assert.NotNull(result);
        var document = await _firestoreDb.Collection("urunler").Document(p_id).GetSnapshotAsync();
        Assert.False(document.Exists);
    }
}