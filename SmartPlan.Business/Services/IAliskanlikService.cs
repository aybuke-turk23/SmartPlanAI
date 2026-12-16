using SmartPlan.Business.Models;
using SmartPlan.Entities;

namespace SmartPlan.Business.Services;

public interface IAliskanlikService
{
    List<Aliskanlik> GetAll();

    List<Aliskanlik> GetAktif();

    Aliskanlik? GetById(int id);

    void Add(Aliskanlik aliskanlik);

    void Update(Aliskanlik aliskanlik);

    void Delete(int id);

    /// <summary>
    /// Alışkanlığı verilen gün için yapıldı olarak işaretler. Varsayılan gün bugündür.
    /// </summary>
    void Isaretle(int aliskanlikId, DateOnly? tarih = null, string? not = null);

    /// <summary>
    /// Verilen gündeki işareti kaldırır. Varsayılan gün bugündür.
    /// </summary>
    void IsaretiKaldir(int aliskanlikId, DateOnly? tarih = null);

    bool YapildiMi(int aliskanlikId, DateOnly? tarih = null);

    /// <summary>
    /// Güncel seri: günlükte art arda gün, haftalıkta hedefin tuttuğu art arda hafta sayısı.
    /// </summary>
    int SeriHesapla(int aliskanlikId, DateOnly? bugun = null);

    /// <summary>
    /// Tüm alışkanlıkları bugünkü durumları ve serileriyle birlikte döndürür (tek seferde, liste ekranı için).
    /// </summary>
    List<AliskanlikOzeti> GetOzetler(DateOnly? bugun = null);
}
