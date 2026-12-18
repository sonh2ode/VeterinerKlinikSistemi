using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Mcp;

[McpServerToolType]
public class KlinikMcpTools
{
    private readonly KlinikServisi _klinikServisi;

    public KlinikMcpTools(KlinikServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Belirtilen hizmet ve tarihte boş olan veteriner hekimleri ve saatleri listeler.")]
    public async Task<string> UygunSaatler(
        [Description("Hizmet ID")] int hizmetId,
        [Description("Tarih (yyyy-MM-dd formatında)")] string tarih)
    {
        if (!DateTime.TryParse(tarih, out var parsedTarih))
            return JsonSerializer.Serialize(new { hata = "Geçersiz tarih formatı. Örnek: 2026-12-20" });

        var sonuc = await _klinikServisi.UygunSaatleriGetirAsync(hizmetId, parsedTarih);
        return JsonSerializer.Serialize(sonuc);
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını döndürür.")]
    public async Task<string> AsiTakvimi(
        [Description("Evcil hayvanın adı (örnek: Pamuk)")] string hayvanAdi)
    {
        var sonuc = await _klinikServisi.AsiTakvimiGetirAsync(hayvanAdi);
        return JsonSerializer.Serialize(sonuc);
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Bekliyor durumunda yeni bir randevu oluşturur; çakışma varsa nedenini açıklar.")]
    public async Task<string> RandevuOlustur(
        [Description("Evcil hayvan ID")] int evcilHayvanId,
        [Description("Veteriner hekim ID")] int veterinerId,
        [Description("Hizmet ID")] int hizmetId,
        [Description("Tarih ve saat (yyyy-MM-dd HH:mm formatında)")] string tarihSaat)
    {
        if (!DateTime.TryParse(tarihSaat, out var parsedTarihSaat))
            return JsonSerializer.Serialize(new { hata = "Geçersiz tarih/saat formatı. Örnek: 2026-12-20 14:00" });

        var sonuc = await _klinikServisi.RandevuOlusturAsync(evcilHayvanId, veterinerId, hizmetId, parsedTarihSaat);
        return JsonSerializer.Serialize(sonuc);
    }
}
