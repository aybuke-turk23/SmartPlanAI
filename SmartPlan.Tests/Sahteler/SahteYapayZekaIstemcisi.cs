using System.Text.Json.Nodes;
using SmartPlan.Business.YapayZeka;

namespace SmartPlan.Tests.Sahteler;

/// <summary>
/// Gemini'ye gitmeden önceden belirlenmiş yanıtı döndüren istemci; gönderilen istemi saklar.
/// </summary>
public sealed class SahteYapayZekaIstemcisi : IYapayZekaIstemcisi
{
    private readonly string _yanit;

    public SahteYapayZekaIstemcisi(string yanit)
    {
        _yanit = yanit;
    }

    public string? SonIstem { get; private set; }

    public int CagriSayisi { get; private set; }

    public Task<string> JsonUretAsync(string sistemTalimati, string istem, JsonObject sema, CancellationToken iptal = default)
    {
        SonIstem = istem;
        CagriSayisi++;
        return Task.FromResult(_yanit);
    }
}
