using System.Linq.Expressions;
using SmartPlan.DataAccess.Repositories;
using SmartPlan.Entities;

namespace SmartPlan.Tests.Sahteler;

/// <summary>
/// Servis testleri için bellekte çalışan repository. Veritabanı gerektirmez;
/// eklenen kayıtlara sırayla Id verir, ilişki yükleme (Include) isteklerini yok sayar.
/// </summary>
public sealed class SahteRepository<T> : IRepository<T> where T : BaseEntity
{
    private int _sonId;

    public List<T> Kayitlar { get; } = [];

    public SahteRepository(params T[] baslangic)
    {
        foreach (var kayit in baslangic)
        {
            Ekle(kayit);
        }
    }

    public List<T> GetAll(params Expression<Func<T, object?>>[] dahilEt) => Kayitlar.ToList();

    public List<T> Find(Expression<Func<T, bool>> filtre, params Expression<Func<T, object?>>[] dahilEt) =>
        Kayitlar.Where(filtre.Compile()).ToList();

    public T? GetById(int id) => Kayitlar.FirstOrDefault(k => k.Id == id);

    public bool Any(Expression<Func<T, bool>> filtre) => Kayitlar.Any(filtre.Compile());

    public void Add(T entity) => Ekle(entity);

    public void Update(T entity)
    {
        if (!Kayitlar.Contains(entity))
        {
            Kayitlar.RemoveAll(k => k.Id == entity.Id);
            Kayitlar.Add(entity);
        }
    }

    public void Delete(T entity) => Kayitlar.Remove(entity);

    private void Ekle(T kayit)
    {
        if (kayit.Id == 0)
            kayit.Id = ++_sonId;
        else
            _sonId = Math.Max(_sonId, kayit.Id);

        Kayitlar.Add(kayit);
    }
}
