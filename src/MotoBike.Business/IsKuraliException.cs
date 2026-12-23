namespace MotoBike.Business;

/// <summary>Bir iş kuralı ihlal edildiğinde fırlatılır; mesajı doğrudan kullanıcıya gösterilir.</summary>
public class IsKuraliException(string mesaj, Exception? ic = null) : Exception(mesaj, ic);
