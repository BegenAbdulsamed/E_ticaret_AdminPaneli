using AdminPanel.Models;
using Google.Cloud.Firestore;

public class FirestoreUserService
{
    private readonly FirestoreDb _firestore;
    public FirestoreUserService(FirestoreDb f)
    {
        _firestore = f;
    }
    public async Task<List<UserFirebaseModel>> GetOrdersAsync()
    {
        QuerySnapshot snapshot = await _firestore.Collection("users2").OrderByDescending("createdAt").GetSnapshotAsync();

        List<UserFirebaseModel> users = new();

        foreach (var document in snapshot.Documents)
        {
            if (document.Exists)
            {

                var user = document.ConvertTo<UserFirebaseModel>();
                user.Id = document.Id;
                users.Add(user);
            }
        }

        return users;
    }
}