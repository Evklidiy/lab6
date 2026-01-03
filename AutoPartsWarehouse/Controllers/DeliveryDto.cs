namespace AutoPartsWarehouse.Models;

public class DeliveryDto
{
    public int DeliveryId { get; set; }
    public DateTime DeliveryDate { get; set; }
    public string Status { get; set; } = null!;
    public int SupplierId { get; set; }
    public string? SupplierName { get; set; } // Для вывода имени вместо ID
}

public class DeliveryCreateDto
{
    public DateTime DeliveryDate { get; set; }
    public string Status { get; set; } = null!;
    public int SupplierId { get; set; }
}