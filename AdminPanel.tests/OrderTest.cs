using Xunit;
using AdminPanel.Data;

namespace AdminPanel.Tests;

public class OrderTest
{
    [Fact]
    public void OrderItemdan_AraHesaplama_VarsaTDon()
    {
        var order = new Order
        {
         OrderItems = new List<OrderItem>
         {
            new OrderItem
            {
                UrunAdi = "ürün 1",
                Fiyat = 500,
                Miktar = 4,
            },
            new OrderItem
            {
                UrunAdi="ürün 2",
                Fiyat = 350,
                Miktar = 2,
            }
         }
        };
        var result = order.AraToplam();
        Assert.Equal(2700,result);
    }
    [Fact]
    public void OrderItemdan_ToplamHesaplama_VarsaTDon()
    {
        var order = new Order
        {
         OrderItems = new List<OrderItem>
         {
            new OrderItem
            {
                UrunAdi = "ürün 1",
                Fiyat = 500,
                Miktar = 4,
            },
            new OrderItem
            {
                UrunAdi="ürün 2",
                Fiyat = 350,
                Miktar = 2,
            }
         }
        };
        var result = order.Toplam();
        Assert.Equal(3240,result);
    }
    [Fact]
    public void TestName()
    {
        var order = new Order
        {
            OrderItems = new List<OrderItem>()
        };
        var result = order.AraToplam();
        Assert.Equal(0,result);
    }
}