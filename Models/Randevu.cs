using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinikSistemi.Models;
public class Randevu
{
    public int Id { get; set; }
    [Required, Display(Name = "Randevu Tarihi ve Saati")]
    public DateTime RandevuTarihi { get; set; }
    [Display(Name = "Şikayet / Not")]
    public string? Notlar { get; set; }
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
    [Display(Name = "Veteriner Hekim")]
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }
    [Display(Name = "Hizmet")]
    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }
}
