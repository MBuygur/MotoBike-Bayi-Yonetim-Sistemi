namespace MotoBike.AI;

/// <summary>Yapay zeka sağlayıcılarının ortak arayüzü. Uygulama hangi sağlayıcının kullanıldığını bilmez.</summary>
public interface IAIService
{
    string Ad { get; }

    Task<string> YanitAlAsync(string sistemTalimati, string mesaj, CancellationToken iptal = default);
}

public class YapayZekaException(string mesaj, Exception? ic = null) : Exception(mesaj, ic);
