using SmartPlan.Business.Services;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.Servisler;

/// <summary>
/// 14-20 Aralık 2026 haftası; "şimdi" perşembe 17 Aralık 12:00.
/// </summary>
public class RaporServiceTests
{
    private static readonly DateTime Simdi = new(2026, 12, 17, 12, 0, 0);
    private static readonly DateTime Eski = new(2026, 12, 1, 9, 0, 0);

    private static DateTime S(int gun, int saat, int dakika = 0) => new(2026, 12, gun, saat, dakika, 0);

    private static DateOnly G(int gun) => new(2026, 12, gun);

    private readonly SahteRepository<Gorev> _gorevler = new(
        new Gorev { Baslik = "Tamamlanan", Durum = GorevDurumu.Tamamlandi, TamamlanmaTarihi = S(15, 10), OlusturmaTarihi = Eski },
        new Gorev { Baslik = "Kaçırılan", SonTarih = S(16, 17), OlusturmaTarihi = Eski },
        new Gorev { Baslik = "Açık", SonTarih = S(19, 23, 59), Oncelik = Oncelik.Yuksek, OlusturmaTarihi = Eski },
        new Gorev { Baslik = "Gelecek hafta", SonTarih = S(22, 12), OlusturmaTarihi = Eski },
        new Gorev { Baslik = "Geçen hafta bitti", Durum = GorevDurumu.Tamamlandi, TamamlanmaTarihi = S(13, 22), OlusturmaTarihi = Eski },
        new Gorev { Baslik = "Bu hafta eklendi", OlusturmaTarihi = S(14, 10) });

    private readonly SahteRepository<PlanOgesi> _planlar = new(
        new PlanOgesi { Baslik = "Ders", Baslangic = S(15, 9), Bitis = S(15, 10, 30) },        // 90 dk
        new PlanOgesi { Baslik = "Gece", Baslangic = S(13, 23), Bitis = S(14, 1) },            // haftaya düşen 60 dk
        new PlanOgesi { Baslik = "Gelecek hafta", Baslangic = S(21, 9), Bitis = S(21, 10) });

    private readonly SahteRepository<Aliskanlik> _aliskanliklar = new(
        new Aliskanlik { Id = 1, Ad = "Kitap oku", Siklik = Siklik.Gunluk, BaslangicTarihi = G(1) },
        new Aliskanlik { Id = 2, Ad = "Spor", Siklik = Siklik.Haftalik, HaftalikHedef = 2, BaslangicTarihi = G(1) },
        new Aliskanlik { Id = 3, Ad = "Bırakılan", AktifMi = false, BaslangicTarihi = G(1) });

    private readonly SahteRepository<AliskanlikKaydi> _kayitlar = new(
        new AliskanlikKaydi { AliskanlikId = 1, Tarih = G(14) },
        new AliskanlikKaydi { AliskanlikId = 1, Tarih = G(15) },
        new AliskanlikKaydi { AliskanlikId = 1, Tarih = G(17) },
        new AliskanlikKaydi { AliskanlikId = 2, Tarih = G(16) },
        new AliskanlikKaydi { AliskanlikId = 3, Tarih = G(10) });

    private Business.Models.HaftalikOzet Ozet(DateOnly haftadakiBirGun) =>
        new RaporService(_gorevler, _planlar, _aliskanliklar, _kayitlar).GetHaftalikOzet(haftadakiBirGun, Simdi);

    [Fact]
    public void HaftaBasiPazartesidir()
    {
        Assert.Equal(G(14), Ozet(G(19)).HaftaBasi);
        Assert.Equal(G(20), Ozet(G(19)).HaftaSonu);
    }

    [Fact]
    public void GorevSayilariniHesaplar()
    {
        var ozet = Ozet(G(17));

        Assert.Equal(1, ozet.TamamlananGorev);
        Assert.Equal(1, ozet.EklenenGorev);
        Assert.Equal(2, ozet.AcikGorev);
        Assert.Equal(1, ozet.KacirilanGorev);
    }

    [Fact]
    public void GorevListesiHaftaylaIlgiliGorevleriIcerir()
    {
        var satirlar = Ozet(G(17)).Gorevler;

        Assert.Equal(["Kaçırılan", "Açık", "Tamamlanan"], satirlar.Select(s => s.Baslik));
        Assert.True(satirlar[0].Kacirildi);
        Assert.False(satirlar[1].Kacirildi);
        Assert.False(satirlar[2].Kacirildi);
    }

    [Fact]
    public void PlanSuresiHaftaDisinaTasanKismiSaymaz()
    {
        var ozet = Ozet(G(17));

        Assert.Equal(2, ozet.PlanOgesiSayisi);
        Assert.Equal(150, ozet.PlanlananDakika);
    }

    [Fact]
    public void AliskanlikSatirlariniVeBasariOraniniHesaplar()
    {
        var ozet = Ozet(G(17));

        // Pasif ve bu hafta kaydı olmayan alışkanlık listelenmez.
        Assert.Equal(["Kitap oku", "Spor"], ozet.Aliskanliklar.Select(a => a.Ad));

        var kitap = ozet.Aliskanliklar[0];
        Assert.Equal(4, kitap.Hedef);   // pazartesiden bugüne (perşembe) 4 gün
        Assert.Equal(3, kitap.Yapilan);
        Assert.Equal([true, true, false, true, false, false, false], kitap.Gunler);
        Assert.Equal(1, kitap.Seri);

        var spor = ozet.Aliskanliklar[1];
        Assert.Equal(2, spor.Hedef);
        Assert.Equal(1, spor.Yapilan);
        Assert.Equal(0.5, spor.Oran);

        Assert.NotNull(ozet.AliskanlikBasariOrani);
        Assert.Equal(4.0 / 6, ozet.AliskanlikBasariOrani!.Value, 6);
    }

    [Fact]
    public void GelecekHaftaIcinHedefYoktur()
    {
        var ozet = Ozet(G(23));

        Assert.All(ozet.Aliskanliklar, a => Assert.Equal(0, a.Hedef));
        Assert.Null(ozet.AliskanlikBasariOrani);
        Assert.Equal(1, ozet.AcikGorev);
        Assert.Equal(0, ozet.KacirilanGorev);
    }
}
