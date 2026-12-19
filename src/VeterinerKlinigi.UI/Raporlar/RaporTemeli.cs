using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace VeterinerKlinigi.UI.Raporlar
{
    /// <summary>
    /// Tüm raporların ortak temeli (soyut sınıf, kalıtım): A4 sayfa, klinik başlığı, rapor adı,
    /// tablo başlıkları, sayfa numarası ve yazdırma tarihi burada bir kez tanımlanır.
    /// Alt sınıflar yalnızca sütunlarını ve veri kaynağını verir.
    /// </summary>
    public abstract class RaporTemeli : XtraReport
    {
        /// <summary>Yazdırılabilir genişlik: A4 (8,27 inç) − 2 × 0,5 inç kenar (rapor birimi 1/100 inç).</summary>
        protected const float SayfaGenisligi = 727f;

        protected static readonly Color AnaRenk = Color.FromArgb(0, 103, 192);
        protected static readonly Color CizgiRengi = Color.FromArgb(210, 214, 220);
        private const string YaziTipi = "Segoe UI";

        protected readonly ReportHeaderBand RaporBasligi = new ReportHeaderBand();
        protected readonly PageHeaderBand SayfaBasligi = new PageHeaderBand();
        protected readonly DetailBand Detay = new DetailBand();
        protected readonly ReportFooterBand RaporAlti = new ReportFooterBand();
        private readonly PageFooterBand sayfaAlti = new PageFooterBand();

        protected RaporTemeli(string raporAdi, string aciklama)
        {
            DisplayName = raporAdi;
            PaperKind = DXPaperKind.A4;
            Margins = new DevExpress.Drawing.DXMargins(50, 50, 50, 50);
            Font = new Font(YaziTipi, 9F);

            Bands.AddRange(new Band[]
            {
                new TopMarginBand { HeightF = 50 }, RaporBasligi, SayfaBasligi, Detay, RaporAlti, sayfaAlti,
                new BottomMarginBand { HeightF = 50 }
            });

            BaslikOlustur(raporAdi, aciklama);
            SayfaAltiOlustur();
            SayfaBasligi.HeightF = 0;
            Detay.HeightF = 0;
            RaporAlti.HeightF = 0;
        }

        private void BaslikOlustur(string raporAdi, string aciklama)
        {
            float y = 0;
            RaporBasligi.Controls.Add(Etiket("VETERİNER KLİNİĞİ YÖNETİM SİSTEMİ", 0, y, SayfaGenisligi, 18, 8.5F, true, AnaRenk));
            y += 20;
            RaporBasligi.Controls.Add(Etiket(raporAdi, 0, y, SayfaGenisligi, 32, 18F, true, Color.Black));
            y += 34;
            if (!string.IsNullOrEmpty(aciklama))
            {
                RaporBasligi.Controls.Add(Etiket(aciklama, 0, y, SayfaGenisligi, 20, 10F, false, Color.DimGray));
                y += 22;
            }
            RaporBasligi.Controls.Add(new XRLine
            {
                LocationF = new PointF(0, y + 4), SizeF = new SizeF(SayfaGenisligi, 4), ForeColor = AnaRenk, LineWidth = 2
            });
            RaporBasligi.HeightF = y + 18;
        }

        private void SayfaAltiOlustur()
        {
            sayfaAlti.HeightF = 30;
            sayfaAlti.Controls.Add(Etiket("Yazdırılma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), 0, 8, 300, 18, 8F, false, Color.Gray));
            sayfaAlti.Controls.Add(new XRPageInfo
            {
                LocationF = new PointF(SayfaGenisligi - 200, 8), SizeF = new SizeF(200, 18),
                PageInfo = PageInfo.NumberOfTotal, TextFormatString = "Sayfa {0} / {1}",
                TextAlignment = TextAlignment.MiddleRight, ForeColor = Color.Gray, Font = new Font(YaziTipi, 8F)
            });
        }

        /// <summary>
        /// Sayfa başlığına sütun başlıklarını, detay bandına her satırda tekrar eden veri hücrelerini ekler.
        /// Hücreler veri kaynağındaki alanlara ifade bağlamasıyla ([Alan]) bağlanır.
        /// </summary>
        protected void TabloOlustur(params RaporSutunu[] sutunlar)
        {
            XRTable baslikTablosu = Tablo(0);
            XRTable veriTablosu = Tablo(0);
            var baslikSatiri = new XRTableRow();
            var veriSatiri = new XRTableRow();

            foreach (RaporSutunu sutun in sutunlar)
            {
                baslikSatiri.Cells.Add(new XRTableCell
                {
                    Text = sutun.Baslik, Weight = sutun.Genislik, TextAlignment = sutun.Hizalama,
                    BackColor = AnaRenk, ForeColor = Color.White, Font = new Font(YaziTipi, 9F, FontStyle.Bold),
                    Padding = new PaddingInfo(4, 4, 0, 0)
                });

                var hucre = new XRTableCell
                {
                    Weight = sutun.Genislik, TextAlignment = sutun.Hizalama, Padding = new PaddingInfo(4, 4, 2, 2),
                    Borders = BorderSide.Bottom, BorderColor = CizgiRengi, CanGrow = true, WordWrap = true
                };
                hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[" + sutun.Alan + "]"));
                if (sutun.Bicim != null)
                {
                    hucre.TextFormatString = sutun.Bicim;
                }
                veriSatiri.Cells.Add(hucre);
            }

            baslikSatiri.HeightF = 26;
            veriSatiri.HeightF = 24;
            baslikTablosu.Rows.Add(baslikSatiri);
            veriTablosu.Rows.Add(veriSatiri);
            baslikTablosu.SizeF = new SizeF(SayfaGenisligi, 26);
            veriTablosu.SizeF = new SizeF(SayfaGenisligi, 24);

            SayfaBasligi.Controls.Add(baslikTablosu);
            SayfaBasligi.HeightF = 26;
            Detay.Controls.Add(veriTablosu);
            Detay.HeightF = 24;
        }

        /// <summary>Rapor sonuna (son sayfanın altına) sağa yaslı bir özet satırı ekler.</summary>
        protected void OzetSatiriEkle(string metin, bool vurgulu)
        {
            float y = RaporAlti.HeightF + (RaporAlti.HeightF == 0 ? 10 : 2);
            RaporAlti.Controls.Add(Etiket(metin, 0, y, SayfaGenisligi, 22, vurgulu ? 11F : 9.5F, vurgulu,
                                          vurgulu ? AnaRenk : Color.Black, TextAlignment.MiddleRight));
            RaporAlti.HeightF = y + 24;
        }

        protected static XRLabel Etiket(string metin, float x, float y, float genislik, float yukseklik, float punto,
                                        bool kalin, Color renk, TextAlignment hizalama = TextAlignment.MiddleLeft)
        {
            return new XRLabel
            {
                Text = metin, LocationF = new PointF(x, y), SizeF = new SizeF(genislik, yukseklik),
                Font = new Font(YaziTipi, punto, kalin ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = renk, TextAlignment = hizalama, CanGrow = true, WordWrap = true
            };
        }

        private static XRTable Tablo(float y)
        {
            return new XRTable { LocationF = new PointF(0, y) };
        }
    }
}
