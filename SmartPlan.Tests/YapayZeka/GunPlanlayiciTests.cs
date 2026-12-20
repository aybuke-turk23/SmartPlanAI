using SmartPlan.Business.Exceptions;
using SmartPlan.Business.YapayZeka;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.YapayZeka;

public class GunPlanlayiciTests
{
    private static readonly DateOnly Gun = new(2026, 12, 21);
    private static readonly DateTime GunBasi = new(2026, 12, 21, 8, 0, 0);
    private static readonly DateTime GunSonu = new(2026, 12, 21, 22, 0, 0);

    private static readonly Gorev[] Gorevler =
    [
        new() { Id = 1, Baslik = "Matematik ödevi", Oncelik = Oncelik.Yuksek },
        new() { Id = 2, Baslik = "Kitap oku", Oncelik = Oncelik.Dusuk },
    ];

    private static DateTime S(int saat, int dakika = 0) => new(2026, 12, 21, saat, dakika, 0);

    private static string Oneri(int gorevId, string baslik, string baslangic, string bitis) =>
        $$"""{"gorevId":{{gorevId}},"baslik":"{{baslik}}","baslangic":"{{baslangic}}","bitis":"{{bitis}}","gerekce":"Test"}""";

    private static string Yanit(params string[] oneriler) =>
        $$"""{"ozet":"Yoğun bir gün.","oneriler":[{{string.Join(",", oneriler)}}]}""";

    private static GunPlaniOnerisi Duzenle(string json, params PlanOgesi[] mevcut) =>
        GunPlanlayici.YanitiDuzenle(json, Gun, GunBasi, GunSonu, Gorevler, mevcut);

    [Fact]
    public void CalismaAraligi_IleriBirGunIcinTamGun()
    {
        var (bas, bit) = GunPlanlayici.CalismaAraligi(Gun, new DateTime(2026, 12, 19, 15, 0, 0));

        Assert.Equal(GunBasi, bas);
        Assert.Equal(GunSonu, bit);
    }

    [Theory]
    [InlineData(10, 7, 10, 15)]
    [InlineData(10, 15, 10, 30)]
    [InlineData(6, 0, 8, 0)] // gün başlamadan önce 08:00'den başlar
    public void CalismaAraligi_BugunIcinSonrakiCeyrekSaattenBaslar(int saat, int dakika, int beklenenSaat, int beklenenDakika)
    {
        var (bas, bit) = GunPlanlayici.CalismaAraligi(Gun, S(saat, dakika));

        Assert.Equal(S(beklenenSaat, beklenenDakika), bas);
        Assert.Equal(GunSonu, bit);
    }

    [Fact]
    public void CalismaAraligi_GunSonunaYakinHataVerir()
    {
        Assert.Throws<IsKuraliException>(() => GunPlanlayici.CalismaAraligi(Gun, S(21, 40)));
    }

    [Fact]
    public void YanitiDuzenle_GecerliOnerileriSiraliVeGoreveBagliDondurur()
    {
        var oneri = Duzenle(Yanit(
            Oneri(2, "Kitap", "13:00", "13:30"),
            Oneri(1, "Ödev", "09:00", "10:30")));

        Assert.Equal("Yoğun bir gün.", oneri.Ozet);
        Assert.Equal(0, oneri.ElenenSayisi);
        Assert.Collection(oneri.Oneriler,
            o =>
            {
                Assert.Equal(1, o.GorevId);
                Assert.Equal("Matematik ödevi", o.GorevBasligi);
                Assert.Equal(S(9), o.Baslangic);
                Assert.Equal(S(10, 30), o.Bitis);
            },
            o => Assert.Equal(2, o.GorevId));
    }

    [Fact]
    public void YanitiDuzenle_CalismaAraligininDisiniKirpar()
    {
        var oneri = Duzenle(Yanit(Oneri(1, "Erken", "07:00", "09:00"), Oneri(2, "Geç", "21:30", "23:00")));

        Assert.Equal(S(8), oneri.Oneriler[0].Baslangic);
        Assert.Equal(GunSonu, oneri.Oneriler[1].Bitis);
    }

    [Fact]
    public void YanitiDuzenle_MevcutPlanlaCakisaniEler()
    {
        var mevcut = new PlanOgesi { Baslik = "Ders", Baslangic = S(10), Bitis = S(12) };

        var oneri = Duzenle(Yanit(Oneri(1, "Ödev", "11:00", "13:00"), Oneri(2, "Kitap", "12:00", "13:00")), mevcut);

        Assert.Single(oneri.Oneriler);
        Assert.Equal(S(12), oneri.Oneriler[0].Baslangic);
        Assert.Equal(1, oneri.ElenenSayisi);
    }

    [Fact]
    public void YanitiDuzenle_BirbiriyleCakisanlardanErkenOlaniTutar()
    {
        var oneri = Duzenle(Yanit(Oneri(2, "Kitap", "09:30", "10:30"), Oneri(1, "Ödev", "09:00", "10:00")));

        Assert.Single(oneri.Oneriler);
        Assert.Equal(1, oneri.Oneriler[0].GorevId);
    }

    [Fact]
    public void YanitiDuzenle_GecersizCokKisaVeBasliksizOnerileriEler()
    {
        var oneri = Duzenle(Yanit(
            Oneri(1, "Saatsiz", "sabah", "10:00"),
            Oneri(1, "Ters", "12:00", "11:00"),
            Oneri(1, "Kısa", "14:00", "14:03"),
            Oneri(0, "", "15:00", "16:00"),
            Oneri(0, "Mola", "16:00", "16:15")));

        Assert.Single(oneri.Oneriler);
        Assert.Equal("Mola", oneri.Oneriler[0].Baslik);
        Assert.Null(oneri.Oneriler[0].GorevId);
        Assert.Equal(4, oneri.ElenenSayisi);
    }

    [Fact]
    public void YanitiDuzenle_BilinmeyenGorevIdBaglantisizKalirBosBaslikGoreveTamamlanir()
    {
        var oneri = Duzenle(Yanit(Oneri(99, "Başka iş", "09:00", "10:00"), Oneri(2, "", "11:00", "12:00")));

        Assert.Null(oneri.Oneriler[0].GorevId);
        Assert.Equal("Başka iş", oneri.Oneriler[0].Baslik);
        Assert.Equal("Kitap oku", oneri.Oneriler[1].Baslik);
    }

    [Fact]
    public void YanitiDuzenle_AnlasilmayanYanitHataVerir()
    {
        Assert.Throws<YapayZekaException>(() => Duzenle("{bozuk"));
    }

    [Fact]
    public async Task OneriAl_GecmisGunuReddeder()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit());

        await Assert.ThrowsAsync<IsKuraliException>(() =>
            new GunPlanlayici(istemci).OneriAlAsync(Gun, Gorevler, [], new DateTime(2026, 12, 22, 9, 0, 0)));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Fact]
    public async Task OneriAl_AcikGorevYoksaReddeder()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit());
        Gorev[] kapali =
        [
            new() { Id = 1, Baslik = "Bitti", Durum = GorevDurumu.Tamamlandi },
            new() { Id = 2, Baslik = "Vazgeçildi", Durum = GorevDurumu.IptalEdildi },
        ];

        await Assert.ThrowsAsync<IsKuraliException>(() =>
            new GunPlanlayici(istemci).OneriAlAsync(Gun, kapali, [], new DateTime(2026, 12, 19, 9, 0, 0)));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Fact]
    public async Task OneriAl_IstemeYalnizcaAcikGorevleriKoyar()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit(Oneri(1, "Ödev", "09:00", "10:00")));
        Gorev[] gorevler = [.. Gorevler, new() { Id = 3, Baslik = "Eski iş", Durum = GorevDurumu.Tamamlandi }];

        var oneri = await new GunPlanlayici(istemci).OneriAlAsync(Gun, gorevler, [], new DateTime(2026, 12, 19, 9, 0, 0));

        Assert.Single(oneri.Oneriler);
        Assert.Contains("Matematik ödevi", istemci.SonIstem);
        Assert.DoesNotContain("Eski iş", istemci.SonIstem);
        Assert.Contains("\"calismaAraligi\":{\"baslangic\":\"08:00\",\"bitis\":\"22:00\"}", istemci.SonIstem);
        Assert.DoesNotContain("kullaniciAnlatimi", istemci.SonIstem);
    }

    [Fact]
    public async Task OneriAl_AnlatimiIstemeKoyarGenisAraliktaPlanlar()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit(
            Oneri(0, "Spor", "07:00", "08:00"),
            Oneri(0, "Ders çalış", "22:30", "24:00")));

        var oneri = await new GunPlanlayici(istemci).OneriAlAsync(Gun, Gorevler, [], new DateTime(2026, 12, 19, 9, 0, 0),
            anlatim: "  Sabah 7'de spora gideceğim, gece de ders çalışacağım.  ");

        Assert.Contains("\"kullaniciAnlatimi\":\"Sabah 7'de spora gideceğim, gece de ders çalışacağım.\"", istemci.SonIstem);
        Assert.Contains("\"calismaAraligi\":{\"baslangic\":\"06:00\",\"bitis\":\"24:00\"}", istemci.SonIstem);

        // Kullanıcının söylediği sabah ve gece saatleri kırpılmaz.
        Assert.Collection(oneri.Oneriler,
            o => Assert.Equal((S(7), S(8)), (o.Baslangic, o.Bitis)),
            o => Assert.Equal((S(22, 30), Gun.ToDateTime(TimeOnly.MinValue).AddDays(1)), (o.Baslangic, o.Bitis)));
    }

    [Fact]
    public async Task OneriAl_AnlatimVarsaAcikGorevOlmadanPlanlar()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit(Oneri(0, "Toplantı", "10:00", "11:00")));

        var oneri = await new GunPlanlayici(istemci).OneriAlAsync(Gun, [], [], new DateTime(2026, 12, 19, 9, 0, 0),
            anlatim: "10'da toplantım var.");

        Assert.Equal("Toplantı", Assert.Single(oneri.Oneriler).Baslik);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task OneriAl_BosAnlatimAnlatimSayilmaz(string? anlatim)
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit());

        await Assert.ThrowsAsync<IsKuraliException>(() =>
            new GunPlanlayici(istemci).OneriAlAsync(Gun, [], [], new DateTime(2026, 12, 19, 9, 0, 0), anlatim: anlatim));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Fact]
    public async Task OneriAl_CokUzunAnlatimiReddeder()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit());

        await Assert.ThrowsAsync<IsKuraliException>(() =>
            new GunPlanlayici(istemci).OneriAlAsync(Gun, Gorevler, [], new DateTime(2026, 12, 19, 9, 0, 0),
                anlatim: new string('a', GunPlanlayici.EnUzunAnlatim + 1)));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Fact]
    public void CalismaAraligi_GenisAralikSabah6GeceYarisi()
    {
        var (bas, bit) = GunPlanlayici.CalismaAraligi(Gun, new DateTime(2026, 12, 19, 9, 0, 0), genis: true);

        Assert.Equal(S(6), bas);
        Assert.Equal(Gun.ToDateTime(TimeOnly.MinValue).AddDays(1), bit);
    }
}
