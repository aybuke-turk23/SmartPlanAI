using System.Text.RegularExpressions;
using SmartPlan.Business.Exceptions;
using SmartPlan.DataAccess.Repositories;
using SmartPlan.Entities;

namespace SmartPlan.Business.Services;

public class KategoriService : IKategoriService
{
    private readonly IRepository<Kategori> _repository;

    public KategoriService(IRepository<Kategori> repository)
    {
        _repository = repository;
    }

    public List<Kategori> GetAll() => _repository.GetAll().OrderBy(k => k.Ad).ToList();

    public Kategori? GetById(int id) => _repository.GetById(id);

    public void Add(Kategori kategori)
    {
        Dogrula(kategori);
        _repository.Add(kategori);
    }

    public void Update(Kategori kategori)
    {
        Dogrula(kategori);
        _repository.Update(kategori);
    }

    /// <summary>
    /// Kategoriyi siler. Bu kategorideki görevler silinmez, kategorisiz kalır.
    /// </summary>
    public void Delete(int id)
    {
        var kategori = _repository.GetById(id)
            ?? throw new IsKuraliException("Silinecek kategori bulunamadı.");

        _repository.Delete(kategori);
    }

    private void Dogrula(Kategori kategori)
    {
        kategori.Ad = kategori.Ad.Trim();

        if (kategori.Ad.Length == 0)
            throw new IsKuraliException("Kategori adı boş olamaz.");

        if (kategori.Ad.Length > 100)
            throw new IsKuraliException("Kategori adı en fazla 100 karakter olabilir.");

        if (kategori.Renk is not null && !Regex.IsMatch(kategori.Renk, "^#[0-9A-Fa-f]{6}$"))
            throw new IsKuraliException("Renk #RRGGBB biçiminde olmalıdır.");

        var adKullaniliyor = _repository.Any(k => k.Ad == kategori.Ad && k.Id != kategori.Id);
        if (adKullaniliyor)
            throw new IsKuraliException($"\"{kategori.Ad}\" adında bir kategori zaten var.");
    }
}
