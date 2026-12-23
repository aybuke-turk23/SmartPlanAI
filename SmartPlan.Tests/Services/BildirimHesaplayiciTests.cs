using SmartPlan.Business.Services;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;

namespace SmartPlan.Tests.Services;

public class BildirimHesaplayiciTests
{
    private static readonly DateTime Simdi = new(2026, 12, 21, 10, 0, 0);

    private static Gorev Gorev(int id, DateTime? son, GorevDurumu durum = GorevDurumu.Yapilacak) =>
        new() { Id = id, Baslik = $"Görev {id}", SonTarih = son, Durum = durum };

    private static PlanOgesi Oge(int id, DateTime baslangic) =>
        new() { Id = id, Baslik = $"Plan {id}", Baslangic = baslangic, Bitis = baslangic.AddHours(1) };

    [Fact]
    public void Son_tarihi_15_dakika_icinde_olan_gorev_bildirilir()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla([Gorev(1, Simdi.AddMinutes(12))], [], Simdi);

        var bildirim = Assert.Single(sonuc);
        Assert.Equal("Görev yaklaşıyor", bildirim.Baslik);
        Assert.Contains("Görev 1", bildirim.Metin);
    }

    [Fact]
    public void Son_tarihi_uzak_olan_gorev_bildirilmez()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla([Gorev(1, Simdi.AddHours(3))], [], Simdi);

        Assert.Empty(sonuc);
    }

    [Fact]
    public void Tamamlanan_ve_iptal_edilen_gorev_bildirilmez()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla(
            [
                Gorev(1, Simdi.AddMinutes(5), GorevDurumu.Tamamlandi),
                Gorev(2, Simdi.AddMinutes(5), GorevDurumu.IptalEdildi),
            ],
            [], Simdi);

        Assert.Empty(sonuc);
    }

    [Fact]
    public void Son_tarihi_yeni_gecmis_gorev_gecikti_olarak_bildirilir()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla([Gorev(1, Simdi.AddMinutes(-20))], [], Simdi);

        Assert.Equal("Görevin süresi doldu", Assert.Single(sonuc).Baslik);
    }

    [Fact]
    public void Bir_saatten_eski_gecikme_bildirilmez()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla([Gorev(1, Simdi.AddHours(-3))], [], Simdi);

        Assert.Empty(sonuc);
    }

    [Fact]
    public void Son_tarihi_olmayan_gorev_bildirilmez()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla([Gorev(1, null)], [], Simdi);

        Assert.Empty(sonuc);
    }

    [Fact]
    public void Yaklasan_plan_ogesi_bildirilir()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla([], [Oge(7, Simdi.AddMinutes(8))], Simdi);

        var bildirim = Assert.Single(sonuc);
        Assert.Equal("Plan başlıyor", bildirim.Baslik);
    }

    [Fact]
    public void Basladigi_anda_olan_veya_uzak_plan_ogesi_bildirilmez()
    {
        var sut = new BildirimHesaplayici();

        var sonuc = sut.Hesapla([], [Oge(1, Simdi), Oge(2, Simdi.AddMinutes(30))], Simdi);

        Assert.Empty(sonuc);
    }

    [Fact]
    public void Ayni_bildirim_ikinci_kez_hesaplanınca_tekrar_gelmez()
    {
        var sut = new BildirimHesaplayici();
        var gorevler = new[] { Gorev(1, Simdi.AddMinutes(10)) };

        var ilk = sut.Hesapla(gorevler, [], Simdi);
        var ikinci = sut.Hesapla(gorevler, [], Simdi.AddMinutes(1));

        Assert.Single(ilk);
        Assert.Empty(ikinci);
    }

    [Fact]
    public void Ayni_gorev_farkli_son_tarihle_yeniden_bildirilir()
    {
        var sut = new BildirimHesaplayici();

        var ilk = sut.Hesapla([Gorev(1, Simdi.AddMinutes(10))], [], Simdi);
        var yeni = sut.Hesapla([Gorev(1, Simdi.AddMinutes(14))], [], Simdi);

        Assert.Single(ilk);
        Assert.Single(yeni);
    }
}
