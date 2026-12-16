using DevExpress.XtraEditors.Controls;

namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// DevExpress düzenleyicilerinin İngilizce varsayılan metinlerinin Türkçe karşılıkları
/// (DevExpress'in Türkçe dil paketi yoktur). Uygulama açılırken <see cref="Etkinlestir"/> ile devreye alınır.
/// </summary>
public sealed class TurkceMetinler : Localizer
{
    public static void Etkinlestir() => Active = new TurkceMetinler();

    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxYesButtonText => "&Evet",
        StringId.XtraMessageBoxNoButtonText => "&Hayır",
        StringId.XtraMessageBoxOkButtonText => "&Tamam",
        StringId.XtraMessageBoxCancelButtonText => "&İptal",
        StringId.XtraMessageBoxAbortButtonText => "&Durdur",
        StringId.XtraMessageBoxRetryButtonText => "&Yeniden Dene",
        StringId.XtraMessageBoxIgnoreButtonText => "&Yoksay",
        _ => base.GetLocalizedString(id),
    };
}
