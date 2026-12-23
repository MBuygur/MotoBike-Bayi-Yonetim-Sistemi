using System.Net.Http.Json;
using System.Text.Json;

namespace MotoBike.AI;

/// <summary>Google Gemini API'sini HttpClient ile çağırır.</summary>
public class GeminiService(HttpClient http, string apiKey, string model = "gemini-2.5-flash") : IAIService
{
    public string Ad => $"Google Gemini ({model})";

    public async Task<string> YanitAlAsync(string sistemTalimati, string mesaj, CancellationToken iptal = default)
    {
        var istek = new
        {
            system_instruction = new { parts = new[] { new { text = sistemTalimati } } },
            contents = new[] { new { role = "user", parts = new[] { new { text = mesaj } } } },
            generationConfig = new { temperature = 0.7 }
        };

        using var mesajIstegi = new HttpRequestMessage(HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent")
        {
            Content = JsonContent.Create(istek)
        };
        mesajIstegi.Headers.Add("x-goog-api-key", apiKey);

        try
        {
            using var yanit = await http.SendAsync(mesajIstegi, iptal);
            var govde = await yanit.Content.ReadAsStringAsync(iptal);
            if (!yanit.IsSuccessStatusCode)
                throw new YapayZekaException($"Gemini isteği başarısız oldu ({(int)yanit.StatusCode}). API anahtarını kontrol edin.");

            using var json = JsonDocument.Parse(govde);
            return json.RootElement.GetProperty("candidates")[0].GetProperty("content")
                .GetProperty("parts")[0].GetProperty("text").GetString()?.Trim()
                ?? throw new YapayZekaException("Gemini boş yanıt döndü.");
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException("Gemini'ye bağlanılamadı. İnternet bağlantısını kontrol edin.", ex);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or IndexOutOfRangeException or JsonException)
        {
            throw new YapayZekaException("Gemini yanıtı okunamadı.", ex);
        }
    }
}
