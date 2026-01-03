using System.Text.Json.Serialization;

namespace AutoPartsWarehouse.Models;

public class Supplier
{
    public int SupplierId { get; set; }
    public string Name { get; set; } = null!; // Название поставщика
    public string Contacts { get; set; } = null!; // Контакты
    public int Rating { get; set; } // Рейтинг

    [JsonIgnore]
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}