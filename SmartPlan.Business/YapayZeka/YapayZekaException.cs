using SmartPlan.Business.Exceptions;

namespace SmartPlan.Business.YapayZeka;

/// <summary>
/// Yapay zeka servisine ulaşılamadığında ya da yanıtı kullanılamadığında fırlatılır.
/// Mesajı doğrudan kullanıcıya gösterilebilir.
/// </summary>
public class YapayZekaException : IsKuraliException
{
    public YapayZekaException(string mesaj)
        : base(mesaj)
    {
    }
}
