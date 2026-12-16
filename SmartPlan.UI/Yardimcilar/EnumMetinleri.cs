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
    /// Bir açılır kutu (ya da grid sütunu düzenleyicisi) için enum seçeneklerini Türkçe metinlerle doldurur.
    /// </summary>
    public static void Doldur<T>(RepositoryItemImageComboBox properties, IReadOnlyDictionary<T, string> metinler)
        where T : struct, Enum
    {
        properties.Items.Clear();

        foreach (var (deger, metin) in metinler)
        {
            properties.Items.Add(new ImageComboBoxItem(metin, deger));
        }
    }
}
