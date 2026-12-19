using SmartPlan.Business.Exceptions;
using SmartPlan.Business.Services;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.Servisler;

public class GorevServiceTests
{
    private readonly SahteRepository<Gorev> _gorevler = new();
    private readonly SahteRepository<Kategori> _kategoriler = new(new Kategori { Id = 1, Ad = "Okul" });
    private readonly GorevService _servis;

    public GorevServiceTests()
    {
        _servis = new GorevService(_gorevler, _kategoriler);
    }

    [Fact]
    public void Add_BasligiKirparakKaydeder()
    {
        _servis.Add(new Gorev { Baslik = "  Rapor yaz  " });

        Assert.Equal("Rapor yaz", Assert.Single(_gorevler.Kayitlar).Baslik);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_BosBasligiReddeder(string baslik)
    {
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Gorev { Baslik = baslik }));
        Assert.Empty(_gorevler.Kayitlar);
    }

    [Fact]
    public void Add_SinirDegerleriniDenetler()
    {
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Gorev { Baslik = new string('a', 201) }));
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Gorev { Baslik = "a", Aciklama = new string('a', 2001) }));
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Gorev { Baslik = "a", TahminiSureDakika = 0 }));

        _servis.Add(new Gorev { Baslik = new string('a', 200), Aciklama = new string('a', 2000), TahminiSureDakika = 1 });
        Assert.Single(_gorevler.Kayitlar);
    }

    [Fact]
    public void Add_OlmayanKategoriyiReddeder()
    {
        Assert.Throws<IsKuraliException>(() => _servis.Add(new Gorev { Baslik = "Ödev", KategoriId = 99 }));

        _servis.Add(new Gorev { Baslik = "Ödev", KategoriId = 1 });
        Assert.Single(_gorevler.Kayitlar);
    }

    [Fact]
    public void Tamamla_TamamlanmaTarihiniYazarGeriAlinincaTemizler()
    {
        var gorev = new Gorev { Baslik = "Ödev" };
        _servis.Add(gorev);
        Assert.Null(gorev.TamamlanmaTarihi);

        _servis.Tamamla(gorev.Id);
        Assert.Equal(GorevDurumu.Tamamlandi, gorev.Durum);
        Assert.NotNull(gorev.TamamlanmaTarihi);

        _servis.DurumDegistir(gorev.Id, GorevDurumu.DevamEdiyor);
        Assert.Null(gorev.TamamlanmaTarihi);
    }

    [Fact]
    public void Update_TamamlanmisGorevinIlkTamamlanmaTarihiniKorur()
    {
        var ilkTarih = new DateTime(2026, 12, 1, 10, 0, 0);
        var gorev = new Gorev { Baslik = "Ödev", Durum = GorevDurumu.Tamamlandi, TamamlanmaTarihi = ilkTarih };
        _servis.Add(gorev);

        gorev.Aciklama = "Ek not";
        _servis.Update(gorev);

        Assert.Equal(ilkTarih, gorev.TamamlanmaTarihi);
    }

    [Fact]
    public void OlmayanGorevIcinIslemHataVerir()
    {
        Assert.Throws<IsKuraliException>(() => _servis.Delete(42));
        Assert.Throws<IsKuraliException>(() => _servis.Tamamla(42));
    }

    [Fact]
    public void GetAll_AcikGorevleriOnceSonTarihVeOncelikSirasiylaDondurur()
    {
        var yakin = new DateTime(2026, 12, 20, 12, 0, 0);
        _servis.Add(new Gorev { Baslik = "Bitmiş", Durum = GorevDurumu.Tamamlandi, SonTarih = yakin.AddDays(-5) });
        _servis.Add(new Gorev { Baslik = "Tarihsiz", Oncelik = Oncelik.Acil });
        _servis.Add(new Gorev { Baslik = "Uzak", SonTarih = yakin.AddDays(3) });
        _servis.Add(new Gorev { Baslik = "Yakın-düşük", SonTarih = yakin, Oncelik = Oncelik.Dusuk });
        _servis.Add(new Gorev { Baslik = "Yakın-acil", SonTarih = yakin, Oncelik = Oncelik.Acil });

        Assert.Equal(
            ["Yakın-acil", "Yakın-düşük", "Uzak", "Tarihsiz", "Bitmiş"],
            _servis.GetAll().Select(g => g.Baslik));
    }

    [Fact]
    public void GetGecikmis_YalnizcaSuresiGecmisAcikGorevleriDondurur()
    {
        var simdi = new DateTime(2026, 12, 19, 12, 0, 0);
        _servis.Add(new Gorev { Baslik = "Gecikmiş", SonTarih = simdi.AddHours(-1) });
        _servis.Add(new Gorev { Baslik = "Gecikmiş ama bitti", SonTarih = simdi.AddHours(-1), Durum = GorevDurumu.Tamamlandi });
        _servis.Add(new Gorev { Baslik = "İptal", SonTarih = simdi.AddHours(-1), Durum = GorevDurumu.IptalEdildi });
        _servis.Add(new Gorev { Baslik = "Gelecek", SonTarih = simdi.AddHours(1) });
        _servis.Add(new Gorev { Baslik = "Tarihsiz" });

        Assert.Equal(["Gecikmiş"], _servis.GetGecikmis(simdi).Select(g => g.Baslik));
    }

    [Fact]
    public void GetGunun_GununAcikGorevleriniDondurur()
    {
        var gun = new DateOnly(2026, 12, 19);
        _servis.Add(new Gorev { Baslik = "Gece yarısı", SonTarih = new DateTime(2026, 12, 19, 0, 0, 0) });
        _servis.Add(new Gorev { Baslik = "Gün sonu", SonTarih = new DateTime(2026, 12, 19, 23, 59, 0) });
        _servis.Add(new Gorev { Baslik = "Ertesi gün", SonTarih = new DateTime(2026, 12, 20, 0, 0, 0) });
        _servis.Add(new Gorev { Baslik = "Bitti", SonTarih = new DateTime(2026, 12, 19, 9, 0, 0), Durum = GorevDurumu.Tamamlandi });

        Assert.Equal(["Gece yarısı", "Gün sonu"], _servis.GetGunun(gun).Select(g => g.Baslik));
    }
}
