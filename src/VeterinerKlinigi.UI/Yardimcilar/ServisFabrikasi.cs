using VeterinerKlinigi.Business.Concrete;
using VeterinerKlinigi.DataAccess.Concrete;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>
    /// Servis nesnelerini repository'leriyle birlikte tek yerde oluşturur.
    /// Formlar her işlem için kısa ömürlü bir KlinikDbContext açar ve servisi buradan alır;
    /// böylece başarısız bir kaydın yarım kalan değişiklikleri sonraki işlemlere karışmaz.
    /// </summary>
    public static class ServisFabrikasi
    {
        public static SahipServisi SahipServisi(KlinikDbContext context)
        {
            return new SahipServisi(new EfSahipRepository(context), new EfHayvanRepository(context));
        }

        public static TurServisi TurServisi(KlinikDbContext context)
        {
            return new TurServisi(new EfRepository<Tur>(context), new EfRepository<Irk>(context),
                                  new EfHayvanRepository(context));
        }

        public static IrkServisi IrkServisi(KlinikDbContext context)
        {
            return new IrkServisi(new EfRepository<Irk>(context), new EfRepository<Tur>(context),
                                  new EfHayvanRepository(context));
        }

        public static VeterinerServisi VeterinerServisi(KlinikDbContext context)
        {
            return new VeterinerServisi(new EfRepository<Veteriner>(context), new EfRandevuRepository(context));
        }

        public static RandevuServisi RandevuServisi(KlinikDbContext context)
        {
            return new RandevuServisi(new EfRandevuRepository(context), new EfHayvanRepository(context),
                                      new EfRepository<Veteriner>(context));
        }

        /// <summary>Tüm repository'ler aynı context'i paylaşır: stok düşüşü ve muayene tek transaction'da kaydedilir.</summary>
        public static MuayeneServisi MuayeneServisi(KlinikDbContext context)
        {
            return new MuayeneServisi(new EfMuayeneRepository(context), new EfHayvanRepository(context),
                                      new EfRepository<Veteriner>(context), new EfIlacRepository(context),
                                      new EfRandevuRepository(context));
        }

        public static AsiServisi AsiServisi(KlinikDbContext context)
        {
            return new AsiServisi(new EfRepository<Asi>(context), new EfRepository<Tur>(context),
                                  new EfAsiKaydiRepository(context));
        }

        public static AsiKaydiServisi AsiKaydiServisi(KlinikDbContext context)
        {
            return new AsiKaydiServisi(new EfAsiKaydiRepository(context), new EfHayvanRepository(context),
                                       new EfRepository<Asi>(context), new EfRepository<Veteriner>(context));
        }

        public static IlacServisi IlacServisi(KlinikDbContext context)
        {
            return new IlacServisi(new EfIlacRepository(context));
        }

        public static HayvanServisi HayvanServisi(KlinikDbContext context)
        {
            return new HayvanServisi(
                new EfHayvanRepository(context),
                new EfSahipRepository(context),
                new EfRepository<Tur>(context),
                new EfRepository<Irk>(context),
                new EfRandevuRepository(context));
        }
    }
}
