using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>
    /// Uygulamanın ortak görünümü: tüm listeler, butonlar ve başlıklar tek yerden aynı şekilde ayarlanır.
    /// Formlar TemelForm'dan türediği için açılırken otomatik uygulanır; tek tek ayar yazmak gerekmez.
    /// </summary>
    public static class Gorunum
    {
        public static readonly Color AnaRenk = Color.FromArgb(0, 103, 192);
        public static readonly Color TehlikeRenk = Color.FromArgb(196, 43, 28);
        private const string DuzenlendiIsareti = "gorunum-uygulandi";

        /// <summary>Buton adına göre (btnKaydet, btnSil...) simge ve renk: ad parçası → simge yolu.</summary>
        private static readonly (string AdParcasi, string Simge)[] ButonSimgeleri =
        {
            ("Kaydet", "SvgImages/Save/Save.svg"),
            ("Yazdir", "SvgImages/Icon Builder/Actions_Print.svg"),
            ("RaporAl", "SvgImages/Business Objects/BO_Report.svg"),
            ("GeriAl", "SvgImages/History/Undo.svg"),
            // "Yenile", "Yeni"yi de içerdiği için listede ondan önce olmalı.
            ("Yenile", "SvgImages/Icon Builder/Actions_Refresh.svg"),
            ("Yeni", "SvgImages/Icon Builder/Actions_Add.svg"),
            ("StokGirisi", "SvgImages/Icon Builder/Actions_Add.svg"),
            ("Ekle", "SvgImages/Icon Builder/Actions_Add.svg"),
            ("Cikar", "SvgImages/Icon Builder/Actions_Remove.svg"),
            ("Sil", "SvgImages/Icon Builder/Actions_Trash.svg"),
            ("Guncelle", "SvgImages/Icon Builder/Actions_Edit.svg"),
            ("Duzelt", "SvgImages/Icon Builder/Actions_Edit.svg"),
            ("Ac", "SvgImages/Icon Builder/Actions_Edit.svg"),
            ("Listele", "SvgImages/Icon Builder/Actions_Refresh.svg"),
            ("Bugun", "SvgImages/Scheduling/Today.svg"),
            ("Tamamlandi", "SvgImages/Icon Builder/Actions_CheckCircled.svg"),
            ("Geldi", "SvgImages/Icon Builder/Actions_Check.svg"),
            ("Gelmedi", "SvgImages/Business Objects/BO_Attention.svg"),
            ("Iptal", "SvgImages/Outlook Inspired/Cancel.svg"),
            ("Vazgec", "SvgImages/Outlook Inspired/Cancel.svg"),
            ("Kapat", "SvgImages/Outlook Inspired/Cancel.svg"),
            ("Muayene", "SvgImages/Business Objects/BO_Note.svg"),
            ("Kart", "SvgImages/Business Objects/BO_Contact.svg"),
            ("Ai", "SvgImages/Icon Builder/Business_Idea.svg"),
            ("Kopyala", "SvgImages/Icon Builder/Actions_Copy.svg"),
        };

        /// <summary>Formdaki tüm kontrolleri dolaşıp ortak görünümü uygular.</summary>
        public static void FormuDuzenle(Control kok)
        {
            foreach (Control kontrol in kok.Controls)
            {
                switch (kontrol)
                {
                    case GridControl grid:
                        foreach (BaseView gorunum in grid.ViewCollection)
                        {
                            if (gorunum is GridView gridView)
                            {
                                ListeyiDuzenle(gridView);
                            }
                        }
                        break;
                    case SimpleButton buton:
                        ButonuDuzenle(buton);
                        break;
                    case SpinEdit sayi:
                        SayiKutusunuDuzenle(sayi);
                        break;
                    case GroupControl grup:
                        grup.AppearanceCaption.Font = new Font(grup.AppearanceCaption.Font, FontStyle.Bold);
                        grup.AppearanceCaption.Options.UseFont = true;
                        break;
                }

                FormuDuzenle(kontrol); // iç içe paneller, sekmeler
            }
        }

        /// <summary>
        /// Sayı kutusuna ilk tıklanışta eski değer (ör. 0) seçilir; yazılan sayı onun yerine geçer.
        /// Seçim fare bırakılınca yapılır, çünkü tıklama imleci yerleştirip daha erken seçimi bozar.
        /// (Tab ile girişte DevExpress zaten tümünü seçer.)
        /// </summary>
        private static void SayiKutusunuDuzenle(SpinEdit sayi)
        {
            bool tiklamaylaGirildi = false;
            sayi.Enter += (s, e) => tiklamaylaGirildi = Control.MouseButtons == MouseButtons.Left;
            sayi.Leave += (s, e) => tiklamaylaGirildi = false;
            sayi.MouseUp += (s, e) =>
            {
                if (tiklamaylaGirildi)
                {
                    tiklamaylaGirildi = false;
                    sayi.BeginInvoke(new Action(sayi.SelectAll));
                }
            };
        }

        /// <summary>Listeler: zebra satırlar, kalın başlık, rahat satır yüksekliği, boş liste mesajı.</summary>
        public static void ListeyiDuzenle(GridView gorunum)
        {
            if (Equals(gorunum.Tag, DuzenlendiIsareti))
            {
                return;
            }
            gorunum.Tag = DuzenlendiIsareti;

            gorunum.OptionsView.EnableAppearanceEvenRow = true;
            gorunum.OptionsView.ShowIndicator = false;
            gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            gorunum.RowHeight = 30;
            gorunum.FocusRectStyle = DrawFocusRectStyle.None;
            gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
            gorunum.Appearance.HeaderPanel.Font = new Font(gorunum.Appearance.HeaderPanel.Font, FontStyle.Bold);
            gorunum.Appearance.HeaderPanel.Options.UseFont = true;

            gorunum.CustomDrawEmptyForeground += BosListeYazisi;
            gorunum.DataSourceChanged += (s, e) => SutunlariDuzenle(gorunum);
            SutunlariDuzenle(gorunum);
        }

        /// <summary>
        /// Kullanıcıya anlamsız gelen "Id" sütunu gizlenir (arama ve seçim için veride kalır);
        /// biçimi verilmemiş tarih ve para sütunlarına Türkçe biçim verilir.
        /// </summary>
        public static void SutunlariDuzenle(GridView gorunum)
        {
            foreach (GridColumn sutun in gorunum.Columns)
            {
                if (sutun.FieldName == "Id")
                {
                    sutun.Visible = false;
                    continue;
                }

                if (!string.IsNullOrEmpty(sutun.DisplayFormat.FormatString))
                {
                    continue; // formun kendisi biçim verdiyse dokunulmaz
                }

                Type tip = Nullable.GetUnderlyingType(sutun.ColumnType) ?? sutun.ColumnType;
                if (tip == typeof(DateTime))
                {
                    sutun.DisplayFormat.FormatType = FormatType.DateTime;
                    sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
                }
                else if (tip == typeof(decimal))
                {
                    sutun.DisplayFormat.FormatType = FormatType.Numeric;
                    sutun.DisplayFormat.FormatString = "N2";
                }
            }
        }

        private static void BosListeYazisi(object sender, CustomDrawEventArgs e)
        {
            if (!(sender is GridView gorunum) || gorunum.RowCount > 0)
            {
                return;
            }

            using (var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var yazi = new Font(gorunum.Appearance.Row.Font ?? Control.DefaultFont, FontStyle.Italic))
            {
                e.Cache.DrawString("Gösterilecek kayıt yok", yazi, Brushes.Gray, e.Bounds, bicim);
            }
        }

        /// <summary>
        /// Buton adına göre simge eklenir; Kaydet ana renkte, Sil kırmızı yazılı olur.
        /// Simge sığmayacak kadar dar butonlarda sadece yazı kalır (yazı kesilmesin diye).
        /// </summary>
        public static void ButonuDuzenle(SimpleButton buton)
        {
            string ad = buton.Name ?? string.Empty;
            string simge = ButonSimgeleri.FirstOrDefault(s => ad.Contains(s.AdParcasi, StringComparison.Ordinal)).Simge;

            int gerekenGenislik = TextRenderer.MeasureText(buton.Text, buton.Font).Width + 46;
            if (simge != null && buton.ImageOptions.SvgImage == null && buton.Width >= gerekenGenislik)
            {
                buton.ImageOptions.SvgImage = Simgeler.Getir(simge);
                buton.ImageOptions.SvgImageSize = new Size(16, 16);
            }

            if (ad.Contains("Kaydet", StringComparison.Ordinal))
            {
                buton.Appearance.BackColor = AnaRenk;
                buton.Appearance.ForeColor = Color.White;
                buton.Appearance.Font = new Font(buton.Font, FontStyle.Bold);
                buton.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.Full; // simge de beyaz
                buton.Appearance.Options.UseBackColor = true;
                buton.Appearance.Options.UseForeColor = true;
                buton.Appearance.Options.UseFont = true;
            }
            else if (ad.Contains("Sil", StringComparison.Ordinal))
            {
                buton.Appearance.ForeColor = TehlikeRenk;
                buton.Appearance.Options.UseForeColor = true;
            }
        }
    }
}
