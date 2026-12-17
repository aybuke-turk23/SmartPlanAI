using SmartPlan.Business.Helpers;
using SmartPlan.Business.Models;
using SmartPlan.DataAccess.Repositories;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Services;

public class RaporService : IRaporService
{
    private readonly IRepository<Gorev> _gorevRepository;
    private readonly IRepository<PlanOgesi> _planRepository;
    private readonly IRepository<Aliskanlik> _aliskanlikRepository;
    private readonly IRepository<AliskanlikKaydi> _kayitRepository;

    public RaporService(IRepository<Gorev> gorevRepository, IRepository<PlanOgesi> planRepository,
        IRepository<Aliskanlik> aliskanlikRepository, IRepository<AliskanlikKaydi> kayitRepository)
    {
        _gorevRepository = gorevRepository;
        _planRepository = planRepository;
        _aliskanlikRepository = aliskanlikRepository;
        _kayitRepository = kayitRepository;
    }

    public HaftalikOzet GetHaftalikOzet(DateOnly haftadakiBirGun, DateTime? simdi = null)
    {
        var an = simdi ?? DateTime.Now;
        var bugun = DateOnly.FromDateTime(an);
        var haftaBasi = SeriHesaplayici.HaftaBasi(haftadakiBirGun);
        var bas = haftaBasi.ToDateTime(TimeOnly.MinValue);
        var son = bas.AddDays(7);

        var gorevler = _gorevRepository.Find(
            g => (g.TamamlanmaTarihi >= bas && g.TamamlanmaTarihi < son)
                 || (g.SonTarih >= bas && g.SonTarih < son)
                 || (g.OlusturmaTarihi >= bas && g.OlusturmaTarihi < son),
            g => g.Kategori);

        var planlar = _planRepository.Find(p => p.Baslangic < son && p.Bitis > bas);

        var gorevSatirlari = gorevler
            .Where(g => g.TamamlanmaTarihi >= bas && g.TamamlanmaTarihi < son
                        || g.SonTarih >= bas && g.SonTarih < son)
            .Select(g => new HaftalikGorevSatiri
            {
                Id = g.Id,
                Baslik = g.Baslik,
                Kategori = g.Kategori?.Ad,
                Oncelik = g.Oncelik,
                Durum = g.Durum,
                SonTarih = g.SonTarih,
                TamamlanmaTarihi = g.TamamlanmaTarihi,
                Kacirildi = AcikMi(g) && g.SonTarih < an,
            })
            .OrderBy(s => s.Durum is GorevDurumu.Tamamlandi or GorevDurumu.IptalEdildi)
            .ThenBy(s => s.SonTarih ?? s.TamamlanmaTarihi)
            .ThenByDescending(s => s.Oncelik)
            .ToList();

        var sonTarihiBuHafta = gorevler.Where(g => g.SonTarih >= bas && g.SonTarih < son && AcikMi(g)).ToList();
        var aliskanliklar = AliskanlikSatirlari(haftaBasi, bugun);
        var toplamHedef = aliskanliklar.Sum(a => a.Hedef);

        return new HaftalikOzet
        {
            HaftaBasi = haftaBasi,
            TamamlananGorev = gorevler.Count(g => g.TamamlanmaTarihi >= bas && g.TamamlanmaTarihi < son
                                                 && g.Durum == GorevDurumu.Tamamlandi),
            EklenenGorev = gorevler.Count(g => g.OlusturmaTarihi >= bas && g.OlusturmaTarihi < son),
            AcikGorev = sonTarihiBuHafta.Count,
            KacirilanGorev = sonTarihiBuHafta.Count(g => g.SonTarih < an),
            PlanOgesiSayisi = planlar.Count,
            PlanlananDakika = (int)planlar.Sum(p => (Min(p.Bitis, son) - Max(p.Baslangic, bas)).TotalMinutes),
            AliskanlikBasariOrani = toplamHedef > 0
                ? (double)aliskanliklar.Sum(a => Math.Min(a.Yapilan, a.Hedef)) / toplamHedef
                : null,
            Gorevler = gorevSatirlari,
            Aliskanliklar = aliskanliklar,
        };
    }

    /// <summary>
    /// Hafta içinde var olan alışkanlıklar: aktif olanlar ile bu hafta kaydı bulunan pasifler.
    /// Seri hesabı için alışkanlıkların bütün kayıtları okunur.
    /// </summary>
    private List<HaftalikAliskanlikSatiri> AliskanlikSatirlari(DateOnly haftaBasi, DateOnly bugun)
    {
        var haftaSonu = haftaBasi.AddDays(6);
        var kayitlar = _kayitRepository.GetAll()
            .GroupBy(k => k.AliskanlikId)
            .ToDictionary(g => g.Key, g => g.Select(k => k.Tarih).ToList());

        return _aliskanlikRepository.GetAll()
            .Select(a => (Aliskanlik: a, Tarihler: kayitlar.GetValueOrDefault(a.Id) ?? []))
            .Where(x => x.Aliskanlik.BaslangicTarihi <= haftaSonu || x.Tarihler.Any(t => t >= haftaBasi && t <= haftaSonu))
            .Where(x => x.Aliskanlik.AktifMi || x.Tarihler.Any(t => t >= haftaBasi && t <= haftaSonu))
            .OrderBy(x => x.Aliskanlik.Ad)
            .Select(x =>
            {
                var (a, tarihler) = x;
                var buHafta = tarihler.Where(t => t >= haftaBasi && t <= haftaSonu).ToHashSet();
                var gunler = Enumerable.Range(0, 7).Select(i => buHafta.Contains(haftaBasi.AddDays(i))).ToArray();

                return new HaftalikAliskanlikSatiri
                {
                    Id = a.Id,
                    Ad = a.Ad,
                    Siklik = a.Siklik,
                    Hedef = Hedef(a, haftaBasi, haftaSonu, bugun),
                    Yapilan = buHafta.Count,
                    Gunler = gunler,
                    Seri = SeriHesaplayici.Hesapla(tarihler, a.Siklik, a.HaftalikHedef, haftaSonu < bugun ? haftaSonu : bugun),
                };
            })
            .ToList();
    }

    /// <summary>
    /// Günlük alışkanlıkta, alışkanlığın başladığı günden ve bugünden sınırlanmış hafta günleri;
    /// haftalıkta haftalık hedef (hafta henüz başlamadıysa ya da alışkanlık hafta sonrasında başladıysa 0).
    /// </summary>
    private static int Hedef(Aliskanlik a, DateOnly haftaBasi, DateOnly haftaSonu, DateOnly bugun)
    {
        if (haftaBasi > bugun || a.BaslangicTarihi > haftaSonu)
            return 0;

        if (a.Siklik == Siklik.Haftalik)
            return Math.Max(1, a.HaftalikHedef);

        var ilk = a.BaslangicTarihi > haftaBasi ? a.BaslangicTarihi : haftaBasi;
        var sonGun = haftaSonu < bugun ? haftaSonu : bugun;

        return Math.Max(0, sonGun.DayNumber - ilk.DayNumber + 1);
    }

    private static bool AcikMi(Gorev g) => g.Durum is GorevDurumu.Yapilacak or GorevDurumu.DevamEdiyor;

    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;

    private static DateTime Max(DateTime a, DateTime b) => a > b ? a : b;
}
