namespace VeterinerKlinigi.Entities.Abstract
{
    /// <summary>
    /// Veritabanında tablosu olan her varlığın uyması gereken sözleşme.
    /// Generic repository (IRepository&lt;T&gt; where T : IEntity) bu arayüze dayanır.
    /// </summary>
    public interface IEntity
    {
        int Id { get; set; }
    }
}
