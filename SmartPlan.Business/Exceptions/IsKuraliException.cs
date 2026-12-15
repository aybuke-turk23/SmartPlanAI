namespace SmartPlan.Business.Exceptions;

/// <summary>
/// Bir iş kuralı ihlal edildiğinde fırlatılır. Mesajı doğrudan kullanıcıya gösterilebilir.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj)
        : base(mesaj)
    {
    }
}
