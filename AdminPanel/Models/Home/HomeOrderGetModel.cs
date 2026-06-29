using AdminPanel.Data;

namespace AdminPanel.Models;

public class HomeOrderGetModel
{
    public double ToplamSatis {get;set;}
    public int ToplamSiparis{get;set;}
    public List<Order> Orders{get;set;} = null!;
    public int BugunIptalOlan { get; set; }
    public int BugunKargoOlan { get; set; }
    public int BugunToplamSiparis { get; set; }
}