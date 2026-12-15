using SmartPlan.Entities;
using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Services;

public interface IGorevService
{
    /// <summary>
    /// Tüm görevler, kategorileriyle birlikte.
    /// </summary>
    List<Gorev> GetAll();

    List<Gorev> GetByDurum(GorevDurumu durum);

    List<Gorev> GetByKategori(int kategoriId);

    /// <summary>
    /// Son tarihi verilen gün olan ve kapanmamış görevler.
    /// </summary>
    List<Gorev> GetGunun(DateOnly gun);

    /// <summary>
    /// Son tarihi geçmiş ve kapanmamış görevler.
    /// </summary>
    List<Gorev> GetGecikmis(DateTime? simdi = null);

    Gorev? GetById(int id);

    void Add(Gorev gorev);

    void Update(Gorev gorev);

    void Delete(int id);

    void DurumDegistir(int id, GorevDurumu yeniDurum);

    void Tamamla(int id);
}
