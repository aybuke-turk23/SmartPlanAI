using SmartPlan.Business.Helpers;
using SmartPlan.Entities.Enums;

namespace SmartPlan.Tests;

public class SeriHesaplayiciTests
{
    // 19 Aralık 2026 cumartesidir; o haftanın pazartesisi 14 Aralık.
    private static readonly DateOnly Bugun = new(2026, 12, 19);

    private static DateOnly G(int ay, int gun) => new(2026, ay, gun);

    [Theory]
    [InlineData(14, 14)] // pazartesi
    [InlineData(17, 14)] // perşembe
    [InlineData(19, 14)] // cumartesi
    [InlineData(20, 14)] // pazar haftanın son günüdür
    [InlineData(21, 21)] // sonraki pazartesi
    public void HaftaBasi_PazartesiyiDondurur(int gun, int beklenenPazartesi)
    {
        Assert.Equal(G(12, beklenenPazartesi), SeriHesaplayici.HaftaBasi(G(12, gun)));
    }

    [Fact]
    public void HaftaBasi_AyVeYilSinirindaGeriyeGider()
    {
        // 1 Ocak 2027 cuma; haftası 28 Aralık 2026 pazartesi başlar.
        Assert.Equal(G(12, 28), SeriHesaplayici.HaftaBasi(new DateOnly(2027, 1, 1)));
    }

    [Fact]
    public void Gunluk_KayitYoksaSifir()
    {
        Assert.Equal(0, SeriHesaplayici.Hesapla([], Siklik.Gunluk, 1, Bugun));
    }

    [Fact]
    public void Gunluk_BugunDahilArtArdaGunleriSayar()
    {
        Assert.Equal(3, SeriHesaplayici.Hesapla([G(12, 17), G(12, 18), G(12, 19)], Siklik.Gunluk, 1, Bugun));
    }

    [Fact]
    public void Gunluk_BugunHenuzYapilmadiysaSeriBozulmaz()
    {
        Assert.Equal(3, SeriHesaplayici.Hesapla([G(12, 16), G(12, 17), G(12, 18)], Siklik.Gunluk, 1, Bugun));
    }

    [Fact]
    public void Gunluk_DunYapilmadiysaSeriSifirlanir()
    {
        Assert.Equal(0, SeriHesaplayici.Hesapla([G(12, 16), G(12, 17)], Siklik.Gunluk, 1, Bugun));
    }

    [Fact]
    public void Gunluk_BoslukOncesindekiGunlerSayilmaz()
    {
        Assert.Equal(2, SeriHesaplayici.Hesapla([G(12, 14), G(12, 15), G(12, 17), G(12, 18)], Siklik.Gunluk, 1, Bugun));
    }

    [Fact]
    public void Gunluk_IleriTarihliKayitlarYokSayilir()
    {
        Assert.Equal(1, SeriHesaplayici.Hesapla([G(12, 19), G(12, 20), G(12, 21)], Siklik.Gunluk, 1, Bugun));
    }

    [Fact]
    public void Gunluk_AyniGunTekrarliKayitTekSayilir()
    {
        Assert.Equal(2, SeriHesaplayici.Hesapla([G(12, 18), G(12, 18), G(12, 19)], Siklik.Gunluk, 1, Bugun));
    }

    [Fact]
    public void Haftalik_HedefiTutanArtArdaHaftalariSayar()
    {
        DateOnly[] tarihler =
        [
            G(12, 15), G(12, 16), // bu hafta: 2
            G(12, 8), G(12, 10),  // geçen hafta: 2
            G(12, 1), G(12, 3),   // iki hafta önce: 2
        ];

        Assert.Equal(3, SeriHesaplayici.Hesapla(tarihler, Siklik.Haftalik, 2, Bugun));
    }

    [Fact]
    public void Haftalik_BuHaftaHedefTutmadiysaGecenHaftadanSayar()
    {
        DateOnly[] tarihler = [G(12, 15), G(12, 8), G(12, 10), G(12, 1), G(12, 3)];

        Assert.Equal(2, SeriHesaplayici.Hesapla(tarihler, Siklik.Haftalik, 2, Bugun));
    }

    [Fact]
    public void Haftalik_HedefinAltindaKalanHaftaSeriyiKeser()
    {
        DateOnly[] tarihler = [G(12, 15), G(12, 16), G(12, 8), G(12, 1), G(12, 3)];

        Assert.Equal(1, SeriHesaplayici.Hesapla(tarihler, Siklik.Haftalik, 2, Bugun));
    }

    [Fact]
    public void Haftalik_GecersizHedefBirSayilir()
    {
        Assert.Equal(2, SeriHesaplayici.Hesapla([G(12, 15), G(12, 9)], Siklik.Haftalik, 0, Bugun));
    }
}
