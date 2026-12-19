using SmartPlan.Business.Exceptions;
using SmartPlan.Business.Services;
using SmartPlan.Entities;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.Servisler;

public class PlanServiceTests
{
    private readonly SahteRepository<PlanOgesi> _planlar = new();
    private readonly SahteRepository<Gorev> _gorevler = new(new Gorev { Id = 1, Baslik = "Ödev" });
    private readonly PlanService _servis;

    public PlanServiceTests()
    {
        _servis = new PlanService(_planlar, _gorevler);
    }

    private static DateTime S(int gun, int saat, int dakika = 0) => new(2026, 12, gun, saat, dakika, 0);

    private PlanOgesi Ekle(string baslik, DateTime bas, DateTime bit, int? gorevId = null)
    {
        var oge = new PlanOgesi { Baslik = baslik, Baslangic = bas, Bitis = bit, GorevId = gorevId };
        _servis.Add(oge);
        return oge;
    }

    [Fact]
    public void Add_BitisBaslangictanSonraOlmali()
    {
        Assert.Throws<IsKuraliException>(() => Ekle("Ters", S(21, 10), S(21, 9)));
        Assert.Throws<IsKuraliException>(() => Ekle("Sıfır", S(21, 10), S(21, 10)));
        Assert.Empty(_planlar.Kayitlar);
    }

    [Fact]
    public void Add_BaglananGorevVarOlmali()
    {
        Assert.Throws<IsKuraliException>(() => Ekle("Bağsız", S(21, 9), S(21, 10), gorevId: 99));

        Ekle("Bağlı", S(21, 9), S(21, 10), gorevId: 1);
        Assert.Single(_planlar.Kayitlar);
    }

    [Fact]
    public void GetGun_GunuKesenOgeleriSiraliDondurur()
    {
        Ekle("Öğleden sonra", S(21, 14), S(21, 15));
        Ekle("Gece yarısını aşan", S(20, 23), S(21, 1));
        Ekle("Sabah", S(21, 9), S(21, 10));
        Ekle("Ertesi gün", S(22, 0), S(22, 1));
        Ekle("Önceki gün biten", S(20, 22), S(21, 0));

        Assert.Equal(
            ["Gece yarısını aşan", "Sabah", "Öğleden sonra"],
            _servis.GetGun(new DateOnly(2026, 12, 21)).Select(p => p.Baslik));
    }

    [Fact]
    public void GetHafta_PazartesidenPazaraKadarAlir()
    {
        Ekle("Pazar", S(20, 10), S(20, 11));
        Ekle("Pazartesi", S(21, 10), S(21, 11));
        Ekle("Pazar sonu", S(27, 23), S(27, 23, 30));
        Ekle("Sonraki pazartesi", S(28, 10), S(28, 11));

        Assert.Equal(
            ["Pazartesi", "Pazar sonu"],
            _servis.GetHafta(new DateOnly(2026, 12, 24)).Select(p => p.Baslik));
    }

    [Fact]
    public void CakisanlariBul_KendisiniVeUcUcaGelenleriSaymaz()
    {
        var oge = Ekle("Ders", S(21, 10), S(21, 12));
        Ekle("Önce", S(21, 9), S(21, 10));
        Ekle("Sonra", S(21, 12), S(21, 13));
        Ekle("Çakışan", S(21, 11), S(21, 13));

        Assert.Equal(["Çakışan"], _servis.CakisanlariBul(oge).Select(p => p.Baslik));
    }
}
