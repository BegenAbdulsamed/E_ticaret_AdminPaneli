namespace AdminPanel.Models;

public class ProductDetailEditViewModel
{
    public string Id { get; set; } = string.Empty;

    public string Ad { get; set; } = string.Empty;

    public double Fiyat { get; set; }

    public int Stok { get; set; }

    public string Kategori { get; set; } = string.Empty;

    public string Aciklama { get; set; } = string.Empty;

    public List<ProductFeatureInputModel> Ozellikler { get; set; } = new();
}