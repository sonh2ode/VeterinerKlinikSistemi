using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinikSistemi.Models;
public class Hizmet
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Hizmet adı zorunludur."), Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = string.Empty;
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
    [Required, Display(Name = "Ücret (TL)")]
    public decimal Ucret { get; set; }
}
