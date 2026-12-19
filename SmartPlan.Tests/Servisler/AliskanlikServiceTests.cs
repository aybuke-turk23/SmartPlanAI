using SmartPlan.Business.Exceptions;
using SmartPlan.Business.Services;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.Servisler;

public class AliskanlikServiceTests
{
    private static readonly DateOnly Bugun = DateOnly.FromDateTime(DateTime.Today);

    private readonly SahteRepository<Aliskanlik> _aliskanliklar = new();
    private readonly SahteRepository<AliskanlikKaydi> _kayitlar = new();
    private readonly AliskanlikService _servis;

    public AliskanlikServiceTests()
    {
        _servis = new AliskanlikService(_aliskanliklar, _kayitlar);
    }

    private Aliskanlik Ekle(string ad = "Kitap oku", Siklik siklik = Siklik.Gunluk, int hedef = 1, bool aktif = true)
    {
        var aliskanlik = new Aliskanlik { Ad = ad, Siklik = siklik, HaftalikHedef = hedef, AktifMi = aktif };
        _servis.Add(aliskanlik);
        return aliskanlik;
    }

    [Fact]
    public void Add_GunlukAliskanliginHedefiniBireCeker()
    {
        Assert.Equal(1, Ekle(hedef: 5).HaftalikHedef);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public void Add_HaftalikHedefBirIleYediArasindaOlmali(int hedef)
    {
        Assert.Throws<IsKuraliException>(() => Ekle(siklik: Siklik.Haftalik, hedef: hedef));
    }

    [Fact]
    public void Add_BosAdiReddeder()
    {
        Assert.Throws<IsKuraliException>(() => Ekle(ad: "  "));
    }

    [Fact]
    public void Isaretle_AyniGunIkinciKezKayitEklemez()
    {
        var aliskanlik = Ekle();

        _servis.Isaretle(aliskanlik.Id);
        _servis.Isaretle(aliskanlik.Id);

        var kayit = Assert.Single(_kayitlar.Kayitlar);
        Assert.Equal(Bugun, kayit.Tarih);
        Assert.True(_servis.YapildiMi(aliskanlik.Id));
    }

    [Fact]
    public void Isaretle_IleriTarihiReddeder()
    {
        var aliskanlik = Ekle();

        Assert.Throws<IsKuraliException>(() => _servis.Isaretle(aliskanlik.Id, Bugun.AddDays(1)));
    }

    [Fact]
    public void Isaretle_PasifAliskanligiReddeder()
    {
        var aliskanlik = Ekle(aktif: false);

        Assert.Throws<IsKuraliException>(() => _servis.Isaretle(aliskanlik.Id));
        Assert.Empty(_kayitlar.Kayitlar);
    }

    [Fact]
    public void Isaretle_UzunNotuReddeder()
    {
        var aliskanlik = Ekle();

        Assert.Throws<IsKuraliException>(() => _servis.Isaretle(aliskanlik.Id, not: new string('a', 501)));
    }

    [Fact]
    public void IsaretiKaldir_YalnizcaOGununKaydiniSiler()
    {
        var aliskanlik = Ekle();
        _servis.Isaretle(aliskanlik.Id, Bugun.AddDays(-1));
        _servis.Isaretle(aliskanlik.Id);

        _servis.IsaretiKaldir(aliskanlik.Id);

        Assert.False(_servis.YapildiMi(aliskanlik.Id));
        Assert.True(_servis.YapildiMi(aliskanlik.Id, Bugun.AddDays(-1)));
    }

    [Fact]
    public void SeriHesapla_KayitlardanSeriyiBulur()
    {
        var aliskanlik = Ekle();

        for (var i = 0; i < 4; i++)
        {
            _servis.Isaretle(aliskanlik.Id, Bugun.AddDays(-i));
        }

        Assert.Equal(4, _servis.SeriHesapla(aliskanlik.Id));
    }

    [Fact]
    public void GetOzetler_HerAliskanliginBugunkuDurumunuVerir()
    {
        var kitap = Ekle("Kitap oku");
        var spor = Ekle("Spor", Siklik.Haftalik, 3);
        _servis.Isaretle(kitap.Id);

        var ozetler = _servis.GetOzetler();

        Assert.Equal(["Kitap oku", "Spor"], ozetler.Select(o => o.Ad));
        Assert.True(ozetler[0].BugunYapildi);
        Assert.Equal(1, ozetler[0].Seri);
        Assert.Equal(1, ozetler[0].BuHaftaYapilan);
        Assert.False(ozetler[1].BugunYapildi);
        Assert.Equal(0, ozetler[1].Seri);
    }
}
