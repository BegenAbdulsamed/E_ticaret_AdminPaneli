namespace AdminPanel.Models;


public class OrderDetailModel
{
    public int Id { get; set; }
    public string SiparisNotu { get; set; } = null!;
    public string SiparisDurumu {get;set;} = "beklemede";
    public DateTime SiparisTarihi { get; set; }
    public double ToplamFiyat { get; set; }
    public string Sehir { get; set; } = null!;
    public string AdSoyad { get; set; } = null!;
    public string Telefon { get; set; } = null!;
    public string Adres { get; set; } = null!;
    public List<OrderItemGetModel> OrderItems { get; set; } = new();

    public double AraToplam()
    {
        return OrderItems.Sum(i => i.Fiyat * i.Miktar);
    }

    public double KdvTutari()
    {
        return AraToplam() * 0.20;
    }

    public double HesaplananToplam()
    {
        return AraToplam() * 1.20;
    }
}

public class OrderItemGetModel
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string UrunAdi { get; set; } = null!;
    public double Fiyat { get; set; }
    public int Miktar { get; set; }

    public double SatirToplam()
    {
        return Fiyat * Miktar;
    }
}