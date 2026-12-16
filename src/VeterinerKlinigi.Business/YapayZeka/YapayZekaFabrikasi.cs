namespace VeterinerKlinigi.Business.YapayZeka
{
    /// <summary>Ayarlara göre uygun asistanı oluşturur (anahtar varsa Gemini, yoksa AnahtarsizAsistan).</summary>
    public static class YapayZekaFabrikasi
    {
        public static IYapayZekaAsistani Olustur()
        {
            YapayZekaAyarlari ayarlar = YapayZekaAyarlari.Yukle();
            return ayarlar.AnahtarVarMi
                ? new GeminiAsistani(ayarlar.ApiKey, ayarlar.Model)
                : (IYapayZekaAsistani)new AnahtarsizAsistan();
        }
    }
}
