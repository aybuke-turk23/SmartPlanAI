using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using SmartPlan.Entities.Enums;

namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// Enum değerlerinin arayüzde gösterilecek Türkçe karşılıkları.
/// </summary>
public static class EnumMetinleri
{
    public static readonly IReadOnlyDictionary<Oncelik, string> Oncelikler = new Dictionary<Oncelik, string>
    {
        [Oncelik.Dusuk] = "Düşük",
        [Oncelik.Orta] = "Orta",
        [Oncelik.Yuksek] = "Yüksek",
        [Oncelik.Acil] = "Acil",
    };

    public static readonly IReadOnlyDictionary<GorevDurumu, string> GorevDurumlari = new Dictionary<GorevDurumu, string>
    {
        [GorevDurumu.Yapilacak] = "Yapılacak",
        [GorevDurumu.DevamEdiyor] = "Devam Ediyor",
        [GorevDurumu.Tamamlandi] = "Tamamlandı",
        [GorevDurumu.IptalEdildi] = "İptal Edildi",
    };

    public static readonly IReadOnlyDictionary<Siklik, string> Sikliklar = new Dictionary<Siklik, string>
    {
        [Siklik.Gunluk] = "Günlük",
        [Siklik.Haftalik] = "Haftalık",
    };

    /// <summary>
    /// Önceliklerin ve görev durumlarının listelerde ve açılır kutularda metnin yanında gösterilen ikonları.
    /// </summary>
    public static readonly IReadOnlyDictionary<Oncelik, string> OncelikIkonlari = new Dictionary<Oncelik, string>
    {
        [Oncelik.Dusuk] = "hybriddemoicons/editors/priority/hybriddemo_priority low",
        [Oncelik.Orta] = "hybriddemoicons/editors/priority/hybriddemo_priority normal",
        [Oncelik.Yuksek] = "hybriddemoicons/editors/priority/hybriddemo_priority high",
        [Oncelik.Acil] = "hybriddemoicons/editors/priority/hybriddemo_priority urgent",
    };

    public static readonly IReadOnlyDictionary<GorevDurumu, string> GorevDurumuIkonlari = new Dictionary<GorevDurumu, string>
    {
        [GorevDurumu.Yapilacak] = "xaf/state_task_notstarted",
        [GorevDurumu.DevamEdiyor] = "xaf/state_task_inprogress",
        [GorevDurumu.Tamamlandi] = "xaf/state_task_completed",
        [GorevDurumu.IptalEdildi] = "xaf/state_task_deferred",
    };

    /// <summary>
    /// Bir açılır kutu (ya da grid sütunu düzenleyicisi) için enum seçeneklerini Türkçe metinlerle doldurur.
    /// <paramref name="ikonlar"/> verilirse her seçeneğin yanında SVG ikonu gösterilir.
    /// </summary>
    public static void Doldur<T>(RepositoryItemImageComboBox properties, IReadOnlyDictionary<T, string> metinler,
        IReadOnlyDictionary<T, string>? ikonlar = null)
        where T : struct, Enum
    {
        properties.Items.Clear();

        SvgImageCollection? resimler = null;

        if (ikonlar is not null)
        {
            resimler = new SvgImageCollection { ImageSize = new Size(16, 16) };
            properties.SmallImages = resimler;
        }

        foreach (var (deger, metin) in metinler)
        {
            var indeks = -1;

            if (resimler is not null && ikonlar!.TryGetValue(deger, out var ikon))
            {
                resimler.Add(Gorunum.Ikon(ikon));
                indeks = resimler.Count - 1;
            }

            properties.Items.Add(new ImageComboBoxItem(metin, deger, indeks));
        }
    }
}
