using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AdminPanel.Migrations
{
    /// <inheritdoc />
    public partial class DataSeedingForOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "AdSoyad", "AdresSatiri", "PostaKodu", "Sehir", "SiparisNotu", "SiparisTarihi", "Telefon", "ToplamFiyat", "Username" },
                values: new object[,]
                {
                    { 1, "Ahmet Yılmaz", "Kadıköy, Moda Mah. No:12", "34710", "İstanbul", "Kapıda ödeme, hızlı teslimat.", new DateTime(2026, 5, 11, 10, 30, 0, 0, DateTimeKind.Unspecified), "05551234567", 1198.8, "ahmet@example.com" },
                    { 2, "Elif Demir", "Çankaya, Atatürk Bulvarı No:45", "06420", "Ankara", "Kargo gelmeden önce aransın.", new DateTime(2026, 5, 10, 14, 15, 0, 0, DateTimeKind.Unspecified), "05559876543", 2518.8000000000002, "elif@example.com" },
                    { 3, "Mehmet Kaya", "Bornova, Kazım Dirik Mah. No:8", "35040", "İzmir", "Apartman girişine bırakılmasın.", new DateTime(2026, 5, 9, 18, 45, 0, 0, DateTimeKind.Unspecified), "05557654321", 958.79999999999995, "mehmet@example.com" },
                    { 4, "Zeynep Arslan", "Nilüfer, Fatih Sultan Mehmet Bulvarı No:21", "16110", "Bursa", "Ürün hediye paketi yapılabilirse iyi olur.", new DateTime(2026, 5, 8, 11, 20, 0, 0, DateTimeKind.Unspecified), "05553456789", 3117.5999999999999, "zeynep@example.com" },
                    { 5, "Burak Çelik", "Muratpaşa, Lara Cad. No:33", "07100", "Antalya", "Müsait olmazsam güvenliğe bırakılabilir.", new DateTime(2026, 5, 7, 16, 10, 0, 0, DateTimeKind.Unspecified), "05550001122", 1438.8, "burak@example.com" },
                    { 6, "Merve Şahin", "Atakum, Cumhuriyet Mah. No:19", "55200", "Samsun", "Öğleden sonra teslimat tercih edilir.", new DateTime(2026, 5, 6, 13, 5, 0, 0, DateTimeKind.Unspecified), "05558889900", 2278.8000000000002, "merve@example.com" },
                    { 7, "Caner Aydın", "Tepebaşı, Hoşnudiye Mah. No:7", "26130", "Eskişehir", "Sipariş onayı için WhatsApp üzerinden ulaşabilirsiniz.", new DateTime(2026, 5, 5, 21, 25, 0, 0, DateTimeKind.Unspecified), "05557776655", 1678.8, "caner@example.com" },
                    { 8, "Derya Koç", "Selçuklu, Bosna Hersek Mah. No:41", "42250", "Konya", "Adres iş yeridir, 18:00 öncesi gelsin.", new DateTime(2026, 5, 4, 9, 50, 0, 0, DateTimeKind.Unspecified), "05554443322", 2998.8000000000002, "derya@example.com" }
                });

            migrationBuilder.InsertData(
                table: "OrderItem",
                columns: new[] { "Id", "Fiyat", "Miktar", "OrderId", "UrunAdi" },
                values: new object[,]
                {
                    { 1, 499.5, 2, 1, "Mini Taşınabilir Fan" },
                    { 2, 899.5, 2, 2, "Gökyüzü Projektörü" },
                    { 3, 299.5, 1, 2, "LED Masa Lambası" },
                    { 4, 399.5, 2, 3, "Manyetik Telefon Tutucu" },
                    { 5, 649.5, 4, 4, "Şarjlı Sinek Öldürücü Lamba" },
                    { 6, 599.5, 2, 5, "USB Şarjlı Mini Blender" },
                    { 7, 749.5, 2, 6, "Katlanabilir Kamp Lambası" },
                    { 8, 399.5, 1, 6, "Araç İçi Telefon Tutucu" },
                    { 9, 699.5, 2, 7, "Mini Buhar Makinesi" },
                    { 10, 499.5, 3, 8, "Akıllı LED Şerit Işık" },
                    { 11, 999.5, 1, 8, "Bluetooth Kablosuz Kulaklık" },
                    { 12, 149.5, 1, 1, "Type-C Hızlı Şarj Kablosu" },
                    { 13, 199.5, 1, 3, "Pratik Tüy Toplama Rulosu" },
                    { 14, 299.5, 1, 5, "LED Dolap İçi Sensörlü Lamba" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderItem",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
