using SmartPlan.Entities;

namespace SmartPlan.Business.Services;

public interface IKategoriService
{
    List<Kategori> GetAll();

    Kategori? GetById(int id);

    void Add(Kategori kategori);

    void Update(Kategori kategori);

    void Delete(int id);
}
