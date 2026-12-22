using HomeLog.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace HomeLog.Services
{
    public class GeminiArizaServisi : IArizaServisi
    {
        private const string Model = "gemini-3.5-flash";
        private static readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(90) };

        private readonly string anahtar;
        private readonly IArizaServisi yedek;

        public GeminiArizaServisi(string anahtar, IArizaServisi yedek)
        {
            this.anahtar = anahtar;
            this.yedek = yedek;
        }

        public async Task<string> OneriAlAsync(Cihaz cihaz, string sorun)
        {
            try
            {
                string istek =
                    "Sen bir ev cihazları teknik servis danışmanısın. " +
                    $"Cihaz: {cihaz.CihazAdi} (Kategori: {cihaz.KategoriAdi}). " +
                    $"Garanti durumu: {cihaz.GarantiDurumu}. " +
                    $"Kullanıcının anlattığı sorun: {sorun}. " +
                  "Türkçe, en fazla 5 madde yaz. Her madde kısa olsun (en fazla 2 cümle), yeni bir satırda ve 1) 2) 3) şeklinde numaralı olsun. " +
                  "Elektrik, gaz veya cihazı açmayı gerektiren işlerde yetkili servise yönlendir. " +
                  "Yıldız veya diyez gibi biçimlendirme işaretleri kullanma, düz metin yaz.";

                var govde = new { contents = new[] { new { parts = new[] { new { text = istek } } } } };

                string adres = $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent";
                using var mesaj = new HttpRequestMessage(HttpMethod.Post, adres);
                mesaj.Headers.Add("x-goog-api-key", anahtar);
                mesaj.Content = JsonContent.Create(govde);

                using var yanit = await http.SendAsync(mesaj);
                string icerik = await yanit.Content.ReadAsStringAsync();

                if (!yanit.IsSuccessStatusCode)
                    throw new Exception($"Gemini hatası ({(int)yanit.StatusCode})");

                using var belge = JsonDocument.Parse(icerik);
                string? metin = belge.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                if (string.IsNullOrWhiteSpace(metin))
                    throw new Exception("Boş yanıt geldi");

                return metin.Trim().Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            }
            catch (Exception ex)
            {
                string yerel = await yedek.OneriAlAsync(cihaz, sorun);
                return "(Yapay zekâ şu an yanıt veremiyor, yerel öneri gösteriliyor.)" + Environment.NewLine + Environment.NewLine + yerel;
            }
        }
    }
}