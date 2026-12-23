using System.Globalization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraScheduler.Localization;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>
    /// DevExpress bileşenlerinin İngilizce gelen yazılarını Türkçeleştirir. Her bileşen yazılarını bir
    /// "localizer" nesnesinden ister; burada o sınıflardan türeyip GetLocalizedString metodunu
    /// geçersiz kılıyoruz (kalıtım + çok biçimlilik). Çevirisi olmayan yazı temel sınıftan gelir.
    /// </summary>
    public static class Turkce
    {
        /// <summary>Program.Main'de, ilk form açılmadan önce çağrılır.</summary>
        public static void Uygula()
        {
            var tr = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = tr;
            CultureInfo.CurrentCulture = tr;

            GridLocalizer.Active = new TurkceListe();
            Localizer.Active = new TurkceEditor();
            SchedulerLocalizer.Active = new TurkceTakvim();
        }

        /// <summary>Listeler (GridControl): gruplama paneli, arama kutusu ve sütun menüsü.</summary>
        private sealed class TurkceListe : GridLocalizer
        {
            private static readonly Dictionary<GridStringId, string> Ceviriler = new Dictionary<GridStringId, string>
            {
                [GridStringId.GridGroupPanelText] = "Gruplamak için bir sütun başlığını buraya sürükleyin",
                [GridStringId.FindControlFindButton] = "Bul",
                [GridStringId.FindControlClearButton] = "Temizle",
                [GridStringId.FindNullPrompt] = "Aranacak metni yazın...",
                [GridStringId.FilterPanelCustomizeButton] = "Filtreyi Düzenle",
                [GridStringId.PopupFilterAll] = "(Tümü)",
                [GridStringId.PopupFilterCustom] = "(Özel)",
                [GridStringId.PopupFilterBlanks] = "(Boş olanlar)",
                [GridStringId.PopupFilterNonBlanks] = "(Dolu olanlar)",
                [GridStringId.MenuColumnSortAscending] = "Artan Sırala",
                [GridStringId.MenuColumnSortDescending] = "Azalan Sırala",
                [GridStringId.MenuColumnClearSorting] = "Sıralamayı Temizle",
                [GridStringId.MenuColumnClearAllSorting] = "Tüm Sıralamayı Temizle",
                [GridStringId.MenuColumnGroup] = "Bu Sütuna Göre Grupla",
                [GridStringId.MenuColumnUnGroup] = "Grubu Kaldır",
                [GridStringId.MenuColumnRemoveColumn] = "Bu Sütunu Gizle",
                [GridStringId.MenuColumnShowColumn] = "Bu Sütunu Göster",
                [GridStringId.MenuColumnColumnCustomization] = "Sütun Seçici",
                [GridStringId.MenuColumnBestFit] = "Genişliği Sığdır",
                [GridStringId.MenuColumnBestFitAllColumns] = "Genişliği Sığdır (tüm sütunlar)",
                [GridStringId.MenuColumnFilterEditor] = "Filtre Düzenleyici...",
                [GridStringId.MenuColumnClearFilter] = "Filtreyi Temizle",
                [GridStringId.MenuColumnAutoFilterRowShow] = "Filtre Satırını Göster",
                [GridStringId.MenuColumnAutoFilterRowHide] = "Filtre Satırını Gizle",
                [GridStringId.MenuColumnFindFilterShow] = "Arama Panelini Göster",
                [GridStringId.MenuColumnFindFilterHide] = "Arama Panelini Gizle",
                [GridStringId.MenuGroupPanelShow] = "Gruplama Panelini Göster",
                [GridStringId.MenuGroupPanelHide] = "Gruplama Panelini Gizle",
                [GridStringId.MenuColumnGroupBox] = "Gruplama Paneli",
                [GridStringId.MenuGroupPanelFullExpand] = "Tümünü Genişlet",
                [GridStringId.MenuGroupPanelFullCollapse] = "Tümünü Daralt",
                [GridStringId.MenuGroupPanelClearGrouping] = "Gruplamayı Temizle"
            };

            public override string GetLocalizedString(GridStringId id)
            {
                return Ceviriler.TryGetValue(id, out string metin) ? metin : base.GetLocalizedString(id);
            }
        }

        /// <summary>Mesaj kutusu butonları ve tarih seçici.</summary>
        private sealed class TurkceEditor : Localizer
        {
            private static readonly Dictionary<StringId, string> Ceviriler = new Dictionary<StringId, string>
            {
                [StringId.XtraMessageBoxOkButtonText] = "Tamam",
                [StringId.XtraMessageBoxCancelButtonText] = "İptal",
                [StringId.XtraMessageBoxYesButtonText] = "Evet",
                [StringId.XtraMessageBoxNoButtonText] = "Hayır",
                [StringId.DateEditToday] = "Bugün",
                [StringId.DateEditClear] = "Temizle"
            };

            public override string GetLocalizedString(StringId id)
            {
                return Ceviriler.TryGetValue(id, out string metin) ? metin : base.GetLocalizedString(id);
            }
        }

        /// <summary>Randevu takvimindeki önceki/sonraki randevu butonları.</summary>
        private sealed class TurkceTakvim : SchedulerLocalizer
        {
            private static readonly Dictionary<SchedulerStringId, string> Ceviriler = new Dictionary<SchedulerStringId, string>
            {
                [SchedulerStringId.Caption_PrevAppointment] = "Önceki Randevu",
                [SchedulerStringId.Caption_NextAppointment] = "Sonraki Randevu"
            };

            public override string GetLocalizedString(SchedulerStringId id)
            {
                return Ceviriler.TryGetValue(id, out string metin) ? metin : base.GetLocalizedString(id);
            }
        }
    }
}
