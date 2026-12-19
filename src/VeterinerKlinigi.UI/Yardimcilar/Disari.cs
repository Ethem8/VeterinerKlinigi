using System.IO;
using System.Diagnostics;
using DevExpress.XtraGrid;
using DevExpress.XtraReports.UI;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>Rapor önizleme, PDF ve Excel'e aktarma işlemleri tek yerde.</summary>
    public static class Disari
    {
        /// <summary>
        /// Raporu DevExpress'in Ribbon'lu önizleme penceresinde açar. Pencereden yazdırılabilir ve
        /// PDF, Excel, Word gibi biçimlere kaydedilebilir.
        /// </summary>
        public static void Onizle(XtraReport rapor)
        {
            using (rapor)
            {
                rapor.ShowRibbonPreviewDialog();
            }
        }

        /// <summary>Formdaki ilk listeyi (GridControl) Excel dosyasına kaydeder ve isterse açar.</summary>
        public static void ExceleAktar(IWin32Window sahip, GridControl liste, string dosyaAdi)
        {
            if (liste == null)
            {
                Mesaj.Hata(sahip, "Bu ekranda Excel'e aktarılabilecek bir liste yok.");
                return;
            }

            using (var pencere = new SaveFileDialog())
            {
                pencere.Title = "Excel'e aktar";
                pencere.Filter = "Excel dosyası (*.xlsx)|*.xlsx";
                pencere.FileName = dosyaAdi + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                if (pencere.ShowDialog(sahip) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    liste.ExportToXlsx(pencere.FileName);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Mesaj.Hata(sahip, "Dosya kaydedilemedi. Dosya Excel'de açıksa kapatıp tekrar deneyin.\n\n" + ex.Message);
                    return;
                }

                if (Mesaj.Onay(sahip, "Liste Excel'e aktarıldı:\n" + pencere.FileName + "\n\nDosya açılsın mı?"))
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        Mesaj.Hata(sahip, "Dosya açılamadı: " + ex.Message);
                    }
                }
            }
        }

        /// <summary>Bir formun içindeki ilk görünür GridControl'ü bulur (iç içe paneller ve sekmeler dahil).</summary>
        public static GridControl IlkListe(Control kok)
        {
            foreach (Control kontrol in kok.Controls)
            {
                if (kontrol is GridControl grid && grid.Visible)
                {
                    return grid;
                }

                GridControl icteki = IlkListe(kontrol);
                if (icteki != null)
                {
                    return icteki;
                }
            }
            return null;
        }
    }
}
