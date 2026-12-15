using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess.Repositories;

/// <summary>
/// <see cref="IRepository{T}"/> arayüzünün Entity Framework Core ile gerçeklemesi.
/// Her yazma işlemi değişiklikleri hemen veritabanına kaydeder.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly SmartPlanDbContext Context;
    protected readonly DbSet<T> Set;

    public EfRepository(SmartPlanDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public virtual List<T> GetAll(params Expression<Func<T, object?>>[] dahilEt) =>
        Sorgu(dahilEt).ToList();

    public virtual List<T> Find(Expression<Func<T, bool>> filtre, params Expression<Func<T, object?>>[] dahilEt) =>
        Sorgu(dahilEt).Where(filtre).ToList();

    public virtual T? GetById(int id) => Set.Find(id);

    public virtual bool Any(Expression<Func<T, bool>> filtre) => Set.Any(filtre);

    public virtual void Add(T entity)
    {
        Set.Add(entity);
        Context.SaveChanges();
    }

    public virtual void Update(T entity)
    {
        Set.Update(entity);
        Context.SaveChanges();
    }

    public virtual void Delete(T entity)
    {
        Set.Remove(entity);
        Context.SaveChanges();
    }

    private IQueryable<T> Sorgu(Expression<Func<T, object?>>[] dahilEt)
    {
        IQueryable<T> sorgu = Set;

        foreach (var iliski in dahilEt)
        {
            sorgu = sorgu.Include(iliski);
        }

        return sorgu;
    }
}
