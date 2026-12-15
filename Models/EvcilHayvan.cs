using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Hayvan adı en az 2, en fazla 60 karakter olmalıdır.")]
    [Display(Name = "Hasta Adı")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hayvan türü zorunludur (Kedi, Köpek vb.).")]
    [StringLength(40, ErrorMessage = "Tür en fazla 40 karakter olabilir.")]
    [Display(Name = "Türü")]
    public string Tur { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "Cins bilgisi en fazla 60 karakter olabilir.")]
    [Display(Name = "Cinsi")]
    public string? Cins { get; set; }

    [Range(0, 40, ErrorMessage = "Yaş 0 ile 40 arasında olmalıdır.")]
    [Display(Name = "Yaşı")]
    public int Yas { get; set; }

    [Required(ErrorMessage = "Hasta sahibi ad soyad alanı zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Sahip adı en az 3, en fazla 100 karakter olmalıdır.")]
    [Display(Name = "Sahip Ad Soyad")]
    public string SahipAdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "İletişim telefonu zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Sahip Telefon")]
    public string SahipTelefon { get; set; } = string.Empty;
}
