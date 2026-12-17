using SmartPlan.Business.Models;

namespace SmartPlan.Business.Services;

public interface IRaporService
{
    /// <summary>
    /// Verilen günün bulunduğu haftanın (pazartesi-pazar) özeti.
    /// </summary>
    /// <param name="simdi">Şu anki zaman; kaçırılan görevler ve henüz gelmemiş günler buna göre hesaplanır.</param>
    HaftalikOzet GetHaftalikOzet(DateOnly haftadakiBirGun, DateTime? simdi = null);
}
