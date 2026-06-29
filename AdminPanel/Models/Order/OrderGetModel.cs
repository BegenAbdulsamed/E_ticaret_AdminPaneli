using AdminPanel.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdminPanel.Models;


public class OrderGetModel
{
    public int Id { get; set; }
    public int ToplamSiparis { get; set; }
    public int Beklemede { get; set; }
    public int Kargoda { get; set; }
    public double ToplamCiro { get; set; }
    public List<Order> orders { get; set; } = null!;
    public string? Arama { get; set; }
    public string? Durum { get; set; }
    public string? Siralama { get; set; }
    public SelectList? StatusList { get; set; }
    public SelectList? SortList { get; set; }
    public int MevcutSayfa { get; set; }
    public int ItemSayisi { get; set; }//pagesize
    public int TotalItem { get; set; }
    public int TotalSayfa { get; set; }

    public bool HasPreviousPage => MevcutSayfa > 1;
    public bool HasNextPage => MevcutSayfa < TotalSayfa;
}