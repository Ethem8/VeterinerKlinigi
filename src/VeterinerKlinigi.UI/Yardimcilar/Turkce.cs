using System.Globalization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;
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
            PreviewLocalizer.Active = new TurkceOnizleme();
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

        /// <summary>Raporların baskı önizleme penceresi.</summary>
        private sealed class TurkceOnizleme : PreviewLocalizer
        {
            private static readonly Dictionary<PreviewStringId, string> Ceviriler = new Dictionary<PreviewStringId, string>
            {
                [PreviewStringId.PreviewForm_Caption] = "Baskı Önizleme",
                [PreviewStringId.SB_PageOfPages] = "Sayfa {0} / {1}",
                [PreviewStringId.RibbonPreview_Print_Caption] = "Yazdır",
                [PreviewStringId.RibbonPreview_PrintDirect_Caption] = "Hızlı Yazdır",
                [PreviewStringId.RibbonPreview_Parameters_Caption] = "Parametreler",
                [PreviewStringId.RibbonPreview_Find_Caption] = "Bul",
                [PreviewStringId.RibbonPreview_Thumbnails_Caption] = "Küçük Resimler",
                [PreviewStringId.RibbonPreview_DocumentMap_Caption] = "Yer İmleri",
                [PreviewStringId.RibbonPreview_HighlightEditingFields_Caption] = "Düzenleme Alanları",
                [PreviewStringId.RibbonPreview_Open_Caption] = "Aç",
                [PreviewStringId.RibbonPreview_Save_Caption] = "Kaydet",
                [PreviewStringId.RibbonPreview_Scale_Caption] = "Ölçek",
                [PreviewStringId.RibbonPreview_PageMargins_Caption] = "Kenar Boşlukları",
                [PreviewStringId.RibbonPreview_PageOrientation_Caption] = "Yönlendirme",
                [PreviewStringId.RibbonPreview_PaperSize_Caption] = "Kâğıt Boyutu",
                [PreviewStringId.RibbonPreview_ShowFirstPage_Caption] = "İlk Sayfa",
                [PreviewStringId.RibbonPreview_ShowPrevPage_Caption] = "Önceki Sayfa",
                [PreviewStringId.RibbonPreview_ShowNextPage_Caption] = "Sonraki Sayfa",
                [PreviewStringId.RibbonPreview_ShowLastPage_Caption] = "Son Sayfa",
                [PreviewStringId.RibbonPreview_MultiplePages_Caption] = "Çoklu Sayfa",
                [PreviewStringId.RibbonPreview_ZoomOut_Caption] = "Uzaklaştır",
                [PreviewStringId.RibbonPreview_ZoomIn_Caption] = "Yakınlaştır",
                [PreviewStringId.RibbonPreview_Zoom_Caption] = "Yakınlık",
                [PreviewStringId.RibbonPreview_FillBackground_Caption] = "Sayfa Rengi",
                [PreviewStringId.RibbonPreview_Watermark_Caption] = "Filigran",
                [PreviewStringId.RibbonPreview_ExportFile_Caption] = "Dışa Aktar",
                [PreviewStringId.RibbonPreview_SendFile_Caption] = "E-postayla Gönder",
                [PreviewStringId.RibbonPreview_ClosePreview_Caption] = "Kapat",
                [PreviewStringId.RibbonPreview_PageGroup_Document] = "Belge",
                [PreviewStringId.RibbonPreview_PageGroup_Print] = "Yazdırma",
                [PreviewStringId.RibbonPreview_PageGroup_PageSetup] = "Sayfa Yapısı",
                [PreviewStringId.RibbonPreview_PageGroup_Navigation] = "Gezinme",
                [PreviewStringId.RibbonPreview_PageGroup_Zoom] = "Yakınlık",
                [PreviewStringId.RibbonPreview_PageGroup_Background] = "Sayfa Arka Planı",
                [PreviewStringId.RibbonPreview_PageGroup_Export] = "Dışa Aktarma",
                [PreviewStringId.RibbonPreview_PageGroup_Close] = "Kapat"
            };

            public override string GetLocalizedString(PreviewStringId id)
            {
                return Ceviriler.TryGetValue(id, out string metin) ? metin : base.GetLocalizedString(id);
            }
        }
    }
}
