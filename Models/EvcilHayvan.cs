using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinikSistemi.Models;
public class EvcilHayvan
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Hayvan adı zorunludur."), Display(Name = "Hayvan Adı")]
    public string Ad { get; set; } = string.Empty;
    [Required(ErrorMessage = "Tür zorunludur (Kedi, Köpek vb.)."), Display(Name = "Tür")]
    public string Tur { get; set; } = string.Empty;
    [Display(Name = "Cins / Irk")]
    public string? Cins { get; set; }
    [Display(Name = "Yaş")]
    public int Yas { get; set; }
    [Required(ErrorMessage = "Sahip adı zorunludur."), Display(Name = "Sahip Adı Soyadı")]
    public string SahipAdSoyad { get; set; } = string.Empty;
}
