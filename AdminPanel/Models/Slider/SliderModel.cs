using System.ComponentModel.DataAnnotations;
using Google.Cloud.Firestore;

namespace AdminPanel.Models;


public class SliderModel
{
    [Required(ErrorMessage ="Slider Başlığı Zorunlu")]
    public string Title { get; set; } = null!;
    [Required(ErrorMessage ="Slider Resmi Zorunlu")]
    public IFormFile Resim { get; set; } = null!;
}