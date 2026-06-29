using AdminPanel.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Models;

public class DataContext : IdentityDbContext<AppUser>
{
    public DataContext(DbContextOptions<DataContext> options):base(options)
    {
        
    }
    public DbSet<Order> Orders { get; set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>().HasData(
        new Order
        {
            Id = 1,
            SiparisTarihi = new DateTime(2026, 5, 11, 10, 30, 0),
            AdSoyad = "Ahmet Yılmaz",
            Username = "ahmet@example.com",
            Sehir = "İstanbul",
            AdresSatiri = "Kadıköy, Moda Mah. No:12",
            PostaKodu = "34710",
            Telefon = "05551234567",
            ToplamFiyat = 1198.80,
            SiparisNotu = "Kapıda ödeme, hızlı teslimat.",
            SiparisDurumu = "Teslim Edildi"
        },
        new Order
        {
            Id = 2,
            SiparisTarihi = new DateTime(2026, 5, 10, 14, 15, 0),
            AdSoyad = "Elif Demir",
            Username = "elif@example.com",
            Sehir = "Ankara",
            AdresSatiri = "Çankaya, Atatürk Bulvarı No:45",
            PostaKodu = "06420",
            Telefon = "05559876543",
            ToplamFiyat = 2518.80,
            SiparisNotu = "Kargo gelmeden önce aransın.",
            SiparisDurumu = "Kargoda"
        },
        new Order
        {
            Id = 3,
            SiparisTarihi = new DateTime(2026, 5, 9, 18, 45, 0),
            AdSoyad = "Mehmet Kaya",
            Username = "mehmet@example.com",
            Sehir = "İzmir",
            AdresSatiri = "Bornova, Kazım Dirik Mah. No:8",
            PostaKodu = "35040",
            Telefon = "05557654321",
            ToplamFiyat = 958.80,
            SiparisNotu = "Apartman girişine bırakılmasın.",
            SiparisDurumu = "Onaylandı"
        },
        new Order
        {
            Id = 4,
            SiparisTarihi = new DateTime(2026, 5, 8, 11, 20, 0),
            AdSoyad = "Zeynep Arslan",
            Username = "zeynep@example.com",
            Sehir = "Bursa",
            AdresSatiri = "Nilüfer, Fatih Sultan Mehmet Bulvarı No:21",
            PostaKodu = "16110",
            Telefon = "05553456789",
            ToplamFiyat = 3117.60,
            SiparisNotu = "Ürün hediye paketi yapılabilirse iyi olur.",
            SiparisDurumu = "Beklemede"
        },
        new Order
        {
            Id = 5,
            SiparisTarihi = new DateTime(2026, 5, 7, 16, 10, 0),
            AdSoyad = "Burak Çelik",
            Username = "burak@example.com",
            Sehir = "Antalya",
            AdresSatiri = "Muratpaşa, Lara Cad. No:33",
            PostaKodu = "07100",
            Telefon = "05550001122",
            ToplamFiyat = 1438.80,
            SiparisNotu = "Müsait olmazsam güvenliğe bırakılabilir.",
            SiparisDurumu = "Onaylandı"
        },
        new Order
        {
            Id = 6,
            SiparisTarihi = new DateTime(2026, 5, 6, 13, 5, 0),
            AdSoyad = "Merve Şahin",
            Username = "merve@example.com",
            Sehir = "Samsun",
            AdresSatiri = "Atakum, Cumhuriyet Mah. No:19",
            PostaKodu = "55200",
            Telefon = "05558889900",
            ToplamFiyat = 2278.80,
            SiparisNotu = "Öğleden sonra teslimat tercih edilir.",
            SiparisDurumu = "Kargoda"
        },
        new Order
        {
            Id = 7,
            SiparisTarihi = new DateTime(2026, 5, 5, 21, 25, 0),
            AdSoyad = "Caner Aydın",
            Username = "caner@example.com",
            Sehir = "Eskişehir",
            AdresSatiri = "Tepebaşı, Hoşnudiye Mah. No:7",
            PostaKodu = "26130",
            Telefon = "05557776655",
            ToplamFiyat = 1678.80,
            SiparisNotu = "Sipariş onayı için WhatsApp üzerinden ulaşabilirsiniz.",
            SiparisDurumu = "Beklemede"
        },
        new Order
        {
            Id = 8,
            SiparisTarihi = new DateTime(2026, 5, 4, 09, 50, 0),
            AdSoyad = "Derya Koç",
            Username = "derya@example.com",
            Sehir = "Konya",
            AdresSatiri = "Selçuklu, Bosna Hersek Mah. No:41",
            PostaKodu = "42250",
            Telefon = "05554443322",
            ToplamFiyat = 2998.80,
            SiparisNotu = "Adres iş yeridir, 18:00 öncesi gelsin.",
            SiparisDurumu = "Teslim Edildi"
        }
    );

    modelBuilder.Entity<OrderItem>().HasData(
        new OrderItem
        {
            Id = 1,
            OrderId = 1,
            UrunAdi = "Mini Taşınabilir Fan",
            Fiyat = 499.50,
            Miktar = 2
        },
        new OrderItem
        {
            Id = 2,
            OrderId = 2,
            UrunAdi = "Gökyüzü Projektörü",
            Fiyat = 899.50,
            Miktar = 2
        },
        new OrderItem
        {
            Id = 3,
            OrderId = 2,
            UrunAdi = "LED Masa Lambası",
            Fiyat = 299.50,
            Miktar = 1
        },
        new OrderItem
        {
            Id = 4,
            OrderId = 3,
            UrunAdi = "Manyetik Telefon Tutucu",
            Fiyat = 399.50,
            Miktar = 2
        },
        new OrderItem
        {
            Id = 5,
            OrderId = 4,
            UrunAdi = "Şarjlı Sinek Öldürücü Lamba",
            Fiyat = 649.50,
            Miktar = 4
        },
        new OrderItem
        {
            Id = 6,
            OrderId = 5,
            UrunAdi = "USB Şarjlı Mini Blender",
            Fiyat = 599.50,
            Miktar = 2
        },
        new OrderItem
        {
            Id = 7,
            OrderId = 6,
            UrunAdi = "Katlanabilir Kamp Lambası",
            Fiyat = 749.50,
            Miktar = 2
        },
        new OrderItem
        {
            Id = 8,
            OrderId = 6,
            UrunAdi = "Araç İçi Telefon Tutucu",
            Fiyat = 399.50,
            Miktar = 1
        },
        new OrderItem
        {
            Id = 9,
            OrderId = 7,
            UrunAdi = "Mini Buhar Makinesi",
            Fiyat = 699.50,
            Miktar = 2
        },
        new OrderItem
        {
            Id = 10,
            OrderId = 8,
            UrunAdi = "Akıllı LED Şerit Işık",
            Fiyat = 499.50,
            Miktar = 3
        },
        new OrderItem
        {
            Id = 11,
            OrderId = 8,
            UrunAdi = "Bluetooth Kablosuz Kulaklık",
            Fiyat = 999.50,
            Miktar = 1
        },
        new OrderItem
        {
            Id = 12,
            OrderId = 1,
            UrunAdi = "Type-C Hızlı Şarj Kablosu",
            Fiyat = 149.50,
            Miktar = 1
        },
        new OrderItem
        {
            Id = 13,
            OrderId = 3,
            UrunAdi = "Pratik Tüy Toplama Rulosu",
            Fiyat = 199.50,
            Miktar = 1
        },
        new OrderItem
        {
            Id = 14,
            OrderId = 5,
            UrunAdi = "LED Dolap İçi Sensörlü Lamba",
            Fiyat = 299.50,
            Miktar = 1
        }
    );
}
}