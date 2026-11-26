namespace VeterinerKlinigi.Entities.Abstract
{
    /// <summary>
    /// Tüm varlıkların ortak alanları: kimlik, oluşturulma/güncellenme zamanı
    /// ve silinmiş (pasif) işareti. Doğrudan örneği oluşturulamaz.
    /// </summary>
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellenmeTarihi { get; set; }

        /// <summary>
        /// Kayıtlar fiziksel olarak silinmez, pasife alınır (soft delete).
        /// Böylece geçmiş muayene ve randevu kayıtları bozulmaz.
        /// </summary>
        public bool AktifMi { get; set; } = true;
    }
}
