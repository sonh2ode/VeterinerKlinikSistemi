using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public class Randevu
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Lütfen bir evcil hayvan seçiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    [Required(ErrorMessage = "Lütfen bir veteriner hekim seçiniz.")]
    [Display(Name = "Veteriner Hekim")]
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [Required(ErrorMessage = "Lütfen bir klinik hizmeti seçiniz.")]
    [Display(Name = "Hizmet")]
    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    [Required(ErrorMessage = "Randevu tarih ve saati zorunludur.")]
    [Display(Name = "Randevu Tarihi")]
    public DateTime RandevuTarihi { get; set; }

    [StringLength(250, ErrorMessage = "Not alanı en fazla 250 karakter olabilir.")]
    [Display(Name = "Şikayet / Not")]
    public string? Notlar { get; set; }

    [StringLength(30)]
    [Display(Name = "Durum")]
    public string Durum { get; set; } = "Bekliyor";

    [StringLength(500, ErrorMessage = "Muayene notu en fazla 500 karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string? MuayeneNotu { get; set; }
}
