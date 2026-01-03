using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AutoPartsWarehouse.Models;

public class SupplyItem
{
    public int SupplyItemId { get; set; }
    public string PartName { get; set; } = null!; // Название запчасти (или артикул)
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public int DeliveryId { get; set; }
    [JsonIgnore]
    public Delivery? Delivery { get; set; }
}