using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public class Veteriner
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Veteriner ad soyad alanı zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad soyad en az 3, en fazla 100 karakter olmalıdır.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [StringLength(100, ErrorMessage = "Uzmanlık alanı en fazla 100 karakter olabilir.")]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string Telefon { get; set; } = string.Empty;
}
