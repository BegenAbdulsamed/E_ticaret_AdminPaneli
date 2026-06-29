using AdminPanel.Models;
using Google.Cloud.Firestore;

namespace AdminPanel.Services;


public class FirestoreProductService
{
    private readonly FirestoreDb _firestore;
    public FirestoreProductService(FirestoreDb f)
    {
        _firestore = f;
    }
    public async Task AddProductAsync(string productId, Dictionary<string,object> model)
    {
        await _firestore.Collection("urunler").Document(productId).SetAsync(model);
    }
    public async Task UpdateProductAsync(string id, Dictionary<string,object> model)
    {
        await _firestore.Collection("urunler").Document(id).UpdateAsync(model);
    }
    public async Task CreateProductAsync(Dictionary<string,object> model)
    {
        await _firestore.Collection("urunler").AddAsync(model);
    }
    public async Task<WriteResult> DeleteProductAsync(string id)
    {
        return await _firestore.Collection("urunler").Document(id).DeleteAsync();
    }
    public async Task<List<FirebaseProductModel>> GetProductsAsync()
    {
        QuerySnapshot snapshots = await _firestore.Collection("urunler").GetSnapshotAsync();
        List<FirebaseProductModel> products = new();
        foreach(var document in snapshots.Documents)
        {
            var product = document.ConvertTo<FirebaseProductModel>();
            product.Id = document.Id;
            products.Add(product);
        } 
        return products;
    }
    public async Task<FirebaseProductModel?> GetProductWithId(string id)
    {
        DocumentSnapshot document = await _firestore.Collection("urunler").Document(id).GetSnapshotAsync();
        if(!document.Exists)
        {
           return null;
        }
        var model = document.ConvertTo<FirebaseProductModel>();
        model.Id = document.Id;
        return model;
    }
}