using SmartPlan.Business.Exceptions;
using SmartPlan.Business.Services;
using SmartPlan.Entities;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.Servisler;

public class KategoriServiceTests
{
    private readonly SahteRepository<Kategori> _kategoriler = new(
        new Kategori { Id = 1, Ad = "Okul" },
        new Kategori { Id = 2, Ad = "İş" });

    private readonly KategoriService _servis;

    public KategoriServiceTests()
    {
        _servis = new KategoriService(_kategoriler);
    }

    [Fact]
    public void GetAll_AdaGoreSiralar()
    {
        _servis.Add(new Kategori { Ad = "Ev" });

        Assert.Equal(["Ev", "İş", "Okul"], _servis.GetAll().Select(k => k.Ad));
    }

    [Fact]
    public void Add_AdiKirparakKaydeder()
    {
        _servis.Add(new Kategori { Ad = "  Kişisel  " });

        Assert.Contains(_kategoriler.Kayitlar, k => k.Ad == "Kişisel");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_BosAdiReddeder(string ad)
    {
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Kategori { Ad = ad }));
        Assert.Equal(2, _kategoriler.Kayitlar.Count);
    }

    [Fact]
    public void Add_AdUzunlukSiniriniDenetler()
    {
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Kategori { Ad = new string('a', 101) }));

        _servis.Add(new Kategori { Ad = new string('a', 100) });
        Assert.Equal(3, _kategoriler.Kayitlar.Count);
    }

    [Theory]
    [InlineData("#FF8800")]
    [InlineData("#a1b2c3")]
    [InlineData(null)]
    public void Add_GecerliRengiKabulEder(string? renk)
    {
        _servis.Add(new Kategori { Ad = "Spor", Renk = renk });

        Assert.Equal(3, _kategoriler.Kayitlar.Count);
    }

    [Theory]
    [InlineData("FF8800")]
    [InlineData("#FF88")]
    [InlineData("#GG8800")]
    [InlineData("#FF880000")]
    [InlineData("kırmızı")]
    public void Add_GecersizRengiReddeder(string renk)
    {
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Kategori { Ad = "Spor", Renk = renk }));
        Assert.Equal(2, _kategoriler.Kayitlar.Count);
    }

    [Fact]
    public void Add_AyniAdlaIkinciKategoriyiReddeder()
    {
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Kategori { Ad = " Okul " }));
        Assert.Equal(2, _kategoriler.Kayitlar.Count);
    }

    [Fact]
    public void Update_KendiAdiniKorumasinaIzinVerir()
    {
        var okul = _servis.GetById(1)!;
        okul.Renk = "#336699";

        _servis.Update(okul);

        Assert.Equal("#336699", _servis.GetById(1)!.Renk);
    }

    [Fact]
    public void Update_BaskaKategorininAdiniAlamaz()
    {
        var okul = _servis.GetById(1)!;
        okul.Ad = "İş";

        Assert.Throws<IsKuraliException>(() => _servis.Update(okul));
    }

    [Fact]
    public void Delete_KategoriyiSiler()
    {
        _servis.Delete(1);

        Assert.Null(_servis.GetById(1));
        Assert.Single(_kategoriler.Kayitlar);
    }

    [Fact]
    public void Delete_OlmayanKategoriIcinHataVerir()
    {
        Assert.Throws<IsKuraliException>(() => _servis.Delete(99));
        Assert.Equal(2, _kategoriler.Kayitlar.Count);
    }
}
