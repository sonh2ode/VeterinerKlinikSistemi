using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinikSistemi.Models;
public class Veteriner
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Ad Soyad zorunludur."), Display(Name = "Veteriner Hekim")]
    public string AdSoyad { get; set; } = string.Empty;
    [Required(ErrorMessage = "Uzmanlık alanı zorunludur."), Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }
}
