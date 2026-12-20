using SmartPlan.Business.Exceptions;
using SmartPlan.Business.YapayZeka;
using SmartPlan.Tests.Sahteler;

namespace SmartPlan.Tests.YapayZeka;

public class SesCozucuTests
{
    [Fact]
    public async Task YaziyaCevir_SesiEkOlarakGonderirDokumuDondurur()
    {
        var istemci = new SahteYapayZekaIstemcisi("""{"metin":"  Saat 10:00'da toplantım var.  "}""");
        byte[] ses = [1, 2, 3, 4];

        var metin = await new SesCozucu(istemci).YaziyaCevirAsync(ses, "audio/wav");

        Assert.Equal("Saat 10:00'da toplantım var.", metin);
        var ek = Assert.Single(istemci.SonEkler);
        Assert.Equal("audio/wav", ek.MimeTuru);
        Assert.Equal(ses, ek.Veri);
    }

    [Fact]
    public async Task YaziyaCevir_BosKaydiGondermez()
    {
        var istemci = new SahteYapayZekaIstemcisi("""{"metin":"x"}""");

        await Assert.ThrowsAsync<IsKuraliException>(() => new SesCozucu(istemci).YaziyaCevirAsync([]));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Fact]
    public async Task YaziyaCevir_CokBuyukKaydiGondermez()
    {
        var istemci = new SahteYapayZekaIstemcisi("""{"metin":"x"}""");

        await Assert.ThrowsAsync<IsKuraliException>(() =>
            new SesCozucu(istemci).YaziyaCevirAsync(new byte[SesCozucu.EnBuyukBoyut + 1]));
        Assert.Equal(0, istemci.CagriSayisi);
    }

    [Theory]
    [InlineData("""{"metin":""}""")]
    [InlineData("""{"metin":"   "}""")]
    [InlineData("""{}""")]
    public void MetniOku_KonusmaYoksaAnlasilirHataVerir(string json)
    {
        var hata = Assert.Throws<YapayZekaException>(() => SesCozucu.MetniOku(json));

        Assert.Contains("konuşma bulunamadı", hata.Message);
    }

    [Theory]
    [InlineData("metin değil")]
    [InlineData("""{"metin":5}""")]
    public void MetniOku_AnlasilmayanYanittaHataVerir(string json)
    {
        Assert.Throws<YapayZekaException>(() => SesCozucu.MetniOku(json));
    }

    [Fact]
    public void MetniOku_UzunDokumuKirpar()
    {
        var uzun = new string('a', SesCozucu.EnUzunMetin + 50);

        Assert.Equal(SesCozucu.EnUzunMetin, SesCozucu.MetniOku($$"""{"metin":"{{uzun}}"}""").Length);
    }
}
