using System.Net.Http.Json;
using System.Text.Json;

namespace MotoBike.AI;

/// <summary>Bilgisayarda çalışan yerel bir modeli (Ollama) çağırır; internet ve API anahtarı gerekmez.</summary>
public class OllamaService(HttpClient http, string model = "llama3.2", string adres = "http://localhost:11434") : IAIService
{
    public string Ad => $"Ollama ({model})";

    public async Task<string> YanitAlAsync(string sistemTalimati, string mesaj, CancellationToken iptal = default)
    {
        var istek = new
        {
            model,
            stream = false,
            messages = new[]
            {
                new { role = "system", content = sistemTalimati },
                new { role = "user", content = mesaj }
            }
        };

        try
        {
            using var yanit = await http.PostAsJsonAsync($"{adres}/api/chat", istek, iptal);
            yanit.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await yanit.Content.ReadAsStringAsync(iptal));
            return json.RootElement.GetProperty("message").GetProperty("content").GetString()?.Trim()
                   ?? throw new YapayZekaException("Ollama boş yanıt döndü.");
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException("Ollama'ya bağlanılamadı. Ollama'nın çalıştığından emin olun.", ex);
        }
    }
}
