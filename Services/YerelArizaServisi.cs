using System.Globalization;
using HomeLog.Models;

namespace HomeLog.Services
{
    public class YerelArizaServisi : IArizaServisi
    {
        public Task<string> OneriAlAsync(Cihaz cihaz, string sorun)
        {
            var s = sorun.ToLower(new CultureInfo("tr-TR"));
            string oneri;

            if (s.Contains("çalışmıyor") || s.Contains("açılmıyor"))
                oneri = "Önce fişin ve prizin takılı olduğunu, sigortanın atmadığını kontrol edin. Başka bir prizde deneyin.";
            else if (s.Contains("ses") || s.Contains("gürültü"))
                oneri = "Cihazın düz bir zeminde durduğundan ve içinde yabancı cisim olmadığından emin olun.";
            else if (s.Contains("sızıntı") || s.Contains("su akıt") || s.Contains("su kaçır"))
                oneri = "Cihazı hemen kapatıp fişini çekin. Hortum ve bağlantıları kontrol edin.";
            else
                oneri = "Kullanım kılavuzundaki sorun giderme bölümüne bakın ve sorunu daha ayrıntılı yazıp tekrar deneyin.";

            oneri += cihaz.GarantiDevamEdiyor
                ? "\n\nCihazınızın garantisi sürüyor: kendiniz müdahale etmeden yetkili servisle iletişime geçmeniz daha güvenlidir."
                : "\n\nCihazın garantisi bitmiş: özel servisten fiyat teklifi almanızı öneririz.";

            return Task.FromResult(oneri);
        }
    }
}