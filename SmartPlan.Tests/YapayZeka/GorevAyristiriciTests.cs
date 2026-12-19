using SmartPlan.Business.Exceptions;
using SmartPlan.Business.YapayZeka;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.YapayZeka;

public class GorevAyristiriciTests
{
    private static readonly Kategori[] Kategoriler =
    [
        new() { Id = 1, Ad = "Okul" },
        new() { Id = 2, Ad = "İş" },
        new() { Id = 3, Ad = "Kişisel" },
    ];

    private static string Yanit(string baslik = "Fizik raporunu bitir", string aciklama = "", string kategori = "",
        string oncelik = "Orta", string sonTarih = "", string tahminiSure = "0") =>
        $$"""
        {"baslik":"{{baslik}}","aciklama":"{{aciklama}}","kategori":"{{kategori}}","oncelik":"{{oncelik}}","sonTarih":"{{sonTarih}}","tahminiSureDakika":{{tahminiSure}}}
        """;

    [Fact]
    public void YanitiDuzenle_TumAlanlariOkur()
    {
        var gorev = GorevAyristirici.YanitiDuzenle(
            Yanit(aciklama: "Deney sonuçlarını ekle", kategori: "Okul", oncelik: "Yuksek",
                sonTarih: "2026-12-25 17:00", tahminiSure: "90"),
            Kategoriler);

        Assert.Equal(0, gorev.Id);
        Assert.Equal("Fizik raporunu bitir", gorev.Baslik);
        Assert.Equal("Deney sonuçlarını ekle", gorev.Aciklama);
        Assert.Equal(1, gorev.KategoriId);
        Assert.Equal(Oncelik.Yuksek, gorev.Oncelik);
        Assert.Equal(GorevDurumu.Yapilacak, gorev.Durum);
        Assert.Equal(new DateTime(2026, 12, 25, 17, 0, 0), gorev.SonTarih);
        Assert.Equal(90, gorev.TahminiSureDakika);
    }

    [Theory]
    [InlineData("okul", 1)]
    [InlineData("  Okul  ", 1)]
    [InlineData("iş", 2)]     // Türkçe büyük/küçük harf: i ↔ İ
    [InlineData("KİŞİSEL", 3)]
    public void YanitiDuzenle_KategoriyiTurkceKurallarlaEsler(string kategori, int beklenenId)
    {
        var gorev = GorevAyristirici.YanitiDuzenle(Yanit(kategori: kategori), Kategoriler);

        Assert.Equal(beklenenId, gorev.KategoriId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Spor")]
    public void YanitiDuzenle_BilinmeyenKategoriBosKalir(string kategori)
    {
        Assert.Null(GorevAyristirici.YanitiDuzenle(Yanit(kategori: kategori), Kategoriler).KategoriId);
    }

    [Theory]
    [InlineData("acil", Oncelik.Acil)]
    [InlineData("Dusuk", Oncelik.Dusuk)]
    [InlineData("Belirsiz", Oncelik.Orta)]
    [InlineData("9", Oncelik.Orta)]  // sayı olarak okunsa da tanımlı bir öncelik değil
    [InlineData("", Oncelik.Orta)]
    public void YanitiDuzenle_OnceligiOkurYaDaOrtaVarsayar(string oncelik, Oncelik beklenen)
    {
        Assert.Equal(beklenen, GorevAyristirici.YanitiDuzenle(Yanit(oncelik: oncelik), Kategoriler).Oncelik);
    }

    [Fact]
    public void YanitiDuzenle_SaatsizTariheVarsayilanSaatiEkler()
    {
        var gorev = GorevAyristirici.YanitiDuzenle(Yanit(sonTarih: "2026-12-25"), Kategoriler);

        Assert.Equal(new DateTime(2026, 12, 25, 23, 59, 0), gorev.SonTarih);
    }

    [Theory]
    [InlineData("")]
    [InlineData("25.12.2026")]
    [InlineData("yarın")]
    public void YanitiDuzenle_OkunamayanTarihBosKalir(string sonTarih)
    {
        Assert.Null(GorevAyristirici.YanitiDuzenle(Yanit(sonTarih: sonTarih), Kategoriler).SonTarih);
    }

    [Theory]
    [InlineData("0", null)]
    [InlineData("-30", null)]
    [InlineData("1441", null)] // bir günden uzun
    [InlineData("1440", 1440)]
    [InlineData("\"45\"", 45)] // sayı metin olarak gelse de okunur
    public void YanitiDuzenle_TahminiSureyiSinirlar(string sure, int? beklenen)
    {
        Assert.Equal(beklenen, GorevAyristirici.YanitiDuzenle(Yanit(tahminiSure: sure), Kategoriler).TahminiSureDakika);
    }

    [Fact]
    public void YanitiDuzenle_UzunBasligiKisaltir()
    {
        var gorev = GorevAyristirici.YanitiDuzenle(Yanit(baslik: new string('a', 250)), Kategoriler);

        Assert.Equal(200, gorev.Baslik.Length);
    }

    [Fact]
    public void YanitiDuzenle_BosAciklamaNullOlur()
    {
        Assert.Null(GorevAyristirici.YanitiDuzenle(Yanit(aciklama: "   "), Kategoriler).Aciklama);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void YanitiDuzenle_BasliksizYanitHataVerir(string baslik)
    {
        Assert.Throws<YapayZekaException>(() => GorevAyristirici.YanitiDuzenle(Yanit(baslik: baslik), Kategoriler));
    }

    [Theory]
    [InlineData("bu json değil")]
    [InlineData("null")]
    public void YanitiDuzenle_AnlasilmayanYanitHataVerir(string json)
    {
        Assert.Throws<YapayZekaException>(() => GorevAyristirici.YanitiDuzenle(json, Kategoriler));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TaslakOlustur_BosMetniReddeder(string metin)
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit());

        await Assert.ThrowsAsync<IsKuraliException>(() => new GorevAyristirici(istemci).TaslakOlusturAsync(metin, Kategoriler));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Fact]
    public async Task TaslakOlustur_UzunMetniReddeder()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit());
        var metin = new string('a', GorevAyristirici.EnFazlaMetinUzunlugu + 1);

        await Assert.ThrowsAsync<IsKuraliException>(() => new GorevAyristirici(istemci).TaslakOlusturAsync(metin, Kategoriler));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Fact]
    public async Task TaslakOlustur_IstemeMetniZamaniVeKategorileriKoyar()
    {
        var istemci = new SahteYapayZekaIstemcisi(Yanit(kategori: "Okul"));

        var gorev = await new GorevAyristirici(istemci).TaslakOlusturAsync(
            "  cuma fizik raporunu bitir  ", Kategoriler, new DateTime(2026, 12, 19, 10, 30, 0));

        Assert.Equal(1, gorev.KategoriId);
        Assert.NotNull(istemci.SonIstem);
        Assert.Contains("\"metin\":\"cuma fizik raporunu bitir\"", istemci.SonIstem);
        Assert.Contains("\"simdi\":\"2026-12-19 10:30\"", istemci.SonIstem);
        Assert.Contains("\"bugununAdi\":\"Cumartesi\"", istemci.SonIstem);
        Assert.Contains("\"İş\"", istemci.SonIstem);
    }
}
