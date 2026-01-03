namespace AutoPartsWarehouse.Models;

public class Delivery
{
    public int DeliveryId { get; set; }
    public DateTime DeliveryDate { get; set; } = DateTime.Now; // Дата поставки
    public string Status { get; set; } = null!; // Статус (Ожидается/Получена)

    public int SupplierId { get; set; } // Внешний ключ
    public Supplier? Supplier { get; set; }

    public virtual ICollection<SupplyItem> SupplyItems { get; set; } = new List<SupplyItem>();
}