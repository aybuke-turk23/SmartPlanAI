using System.Linq.Expressions;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess.Repositories;

/// <summary>
/// Tüm varlıklar için ortak veri erişim işlemleri.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Tüm kayıtları getirir. <paramref name="dahilEt"/> ile ilişkili varlıklar da yüklenir
    /// (ör. <c>g =&gt; g.Kategori</c>).
    /// </summary>
    List<T> GetAll(params Expression<Func<T, object?>>[] dahilEt);

    /// <summary>
    /// Filtreye uyan kayıtları getirir. <paramref name="dahilEt"/> ile ilişkili varlıklar da yüklenir.
    /// </summary>
    List<T> Find(Expression<Func<T, bool>> filtre, params Expression<Func<T, object?>>[] dahilEt);

    T? GetById(int id);

    bool Any(Expression<Func<T, bool>> filtre);

    void Add(T entity);

    void Update(T entity);

    void Delete(T entity);
}
