using System.ComponentModel;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>Aşı takip listesinde bir satır: hastanın bir aşısının son dozu ve sonraki tarihi.</summary>
    public class AsiTakipSatiri
    {
        public const string Gecikmis = "Gecikmiş";
        public const string Yaklasiyor = "Yaklaşıyor";

        public AsiTakipSatiri(AsiKaydi kayit)
        {
            Id = kayit.Id;
            HayvanId = kayit.HayvanId;
            Hasta = kayit.Hayvan?.Ad + (kayit.Hayvan?.Tur != null ? " (" + kayit.Hayvan.Tur.Ad + ")" : string.Empty);
            Sahip = kayit.Hayvan?.Sahip?.AdSoyad;
            Telefon = kayit.Hayvan?.Sahip?.Telefon;
            Asi = kayit.Asi?.Ad;
            SonUygulama = kayit.UygulamaTarihi;
            SonrakiDoz = kayit.SonrakiTarih;
            KalanGun = kayit.SonrakiTarih.HasValue ? (int)(kayit.SonrakiTarih.Value.Date - DateTime.Today).TotalDays : 0;
            Durum = kayit.GecikmisMi ? Gecikmis : Yaklasiyor;
        }

        [Browsable(false)]
        public int Id { get; }

        [Browsable(false)]
        public int HayvanId { get; }

        [DisplayName("Hasta")]
        public string Hasta { get; }

        [DisplayName("Sahibi")]
        public string Sahip { get; }

        [DisplayName("Telefon")]
        public string Telefon { get; }

        [DisplayName("Aşı")]
        public string Asi { get; }

        [DisplayName("Son Uygulama")]
        public DateTime SonUygulama { get; }

        [DisplayName("Sonraki Doz")]
        public DateTime? SonrakiDoz { get; }

        [DisplayName("Kalan Gün")]
        public int KalanGun { get; }

        [DisplayName("Durum")]
        public string Durum { get; }
    }

    /// <summary>Tüm aşı kayıtları listesinde bir satır.</summary>
    public class AsiKayitSatiri
    {
        public AsiKayitSatiri(AsiKaydi kayit)
        {
            Id = kayit.Id;
            Tarih = kayit.UygulamaTarihi;
            Hasta = kayit.Hayvan?.Ad + (kayit.Hayvan?.Tur != null ? " (" + kayit.Hayvan.Tur.Ad + ")" : string.Empty);
            Sahip = kayit.Hayvan?.Sahip?.AdSoyad;
            Asi = kayit.Asi?.Ad;
            Veteriner = kayit.Veteriner?.AdSoyad;
            SonrakiDoz = kayit.SonrakiTarih;
            SeriNo = kayit.SeriNo;
        }

        [Browsable(false)]
        public int Id { get; }

        [DisplayName("Uygulama Tarihi")]
        public DateTime Tarih { get; }

        [DisplayName("Hasta")]
        public string Hasta { get; }

        [DisplayName("Sahibi")]
        public string Sahip { get; }

        [DisplayName("Aşı")]
        public string Asi { get; }

        [DisplayName("Veteriner")]
        public string Veteriner { get; }

        [DisplayName("Sonraki Doz")]
        public DateTime? SonrakiDoz { get; }

        [DisplayName("Seri No")]
        public string SeriNo { get; }
    }

    /// <summary>Aşı türleri listesinde bir satır.</summary>
    public class AsiTuruSatiri
    {
        public AsiTuruSatiri(Asi asi, string turAdi)
        {
            Id = asi.Id;
            TurId = asi.TurId;
            Ad = asi.Ad;
            Tur = turAdi ?? "Tüm türler";
            TekrarGun = asi.TekrarGun;
            Tekrar = asi.TekrarGun > 0 ? asi.TekrarGun + " günde bir" : "Tek seferlik";
            OlusturulmaTarihi = asi.OlusturulmaTarihi;
        }

        [Browsable(false)]
        public int Id { get; }

        [Browsable(false)]
        public int? TurId { get; }

        [DisplayName("Aşı")]
        public string Ad { get; }

        [DisplayName("Uygulandığı Tür")]
        public string Tur { get; }

        [Browsable(false)]
        public int TekrarGun { get; }

        [DisplayName("Tekrar")]
        public string Tekrar { get; }

        [Browsable(false)]
        public DateTime OlusturulmaTarihi { get; }
    }

    /// <summary>İlaç stok listesinde bir satır.</summary>
    public class IlacSatiri
    {
        public const string Kritik = "Kritik stok";
        public const string SktGecmis = "SKT geçmiş";
        public const string SktYaklasiyor = "SKT yaklaşıyor";
        public const int SktUyariGun = 30;

        public IlacSatiri(Ilac ilac)
        {
            Kaynak = ilac;
            Id = ilac.Id;
            Ad = ilac.Ad;
            EtkenMadde = ilac.EtkenMadde;
            Birim = ReceteSatiri.BirimMetni(ilac.Birim);
            Stok = ilac.StokMiktari;
            KritikSeviye = ilac.KritikSeviye;
            BirimFiyat = ilac.BirimFiyat;
            Skt = ilac.SonKullanmaTarihi;

            if (ilac.SuresiDolmusMu)
            {
                Durum = SktGecmis;
            }
            else if (ilac.StokKritikMi)
            {
                Durum = Kritik;
            }
            else if (ilac.SonKullanmaTarihi.HasValue && ilac.SonKullanmaTarihi.Value.Date <= DateTime.Today.AddDays(SktUyariGun))
            {
                Durum = SktYaklasiyor;
            }
            else
            {
                Durum = "Normal";
            }
        }

        [Browsable(false)]
        public Ilac Kaynak { get; }

        [Browsable(false)]
        public int Id { get; }

        [DisplayName("İlaç")]
        public string Ad { get; }

        [DisplayName("Etken Madde")]
        public string EtkenMadde { get; }

        [DisplayName("Birim")]
        public string Birim { get; }

        [DisplayName("Stok")]
        public int Stok { get; }

        [DisplayName("Kritik Seviye")]
        public int KritikSeviye { get; }

        [DisplayName("Birim Fiyat (₺)")]
        public decimal BirimFiyat { get; }

        [DisplayName("Son Kullanma")]
        public DateTime? Skt { get; }

        [DisplayName("Durum")]
        public string Durum { get; }
    }
}
