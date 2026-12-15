using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinikSistemi.Models;

public class Hizmet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Hizmet adı en az 2, en fazla 100 karakter olmalıdır.")]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Required(ErrorMessage = "Hizmet ücreti zorunludur.")]
    [Range(1, 100000, ErrorMessage = "Ücret 1 TL ile 100.000 TL arasında olmalıdır.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Ücret (₺)")]
    public decimal Ucret { get; set; }
}
