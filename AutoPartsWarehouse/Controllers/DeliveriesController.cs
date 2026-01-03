using AutoPartsWarehouse.Data;
using AutoPartsWarehouse.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsWarehouse.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DeliveriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public DeliveriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Deliveries
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeliveryDto>>> GetDeliveries()
    {
        var data = await _context.Deliveries
            .Include(d => d.Supplier)
            .Select(d => new DeliveryDto
            {
                DeliveryId = d.DeliveryId,
                DeliveryDate = d.DeliveryDate,
                Status = d.Status,
                SupplierId = d.SupplierId,
                SupplierName = d.Supplier != null ? d.Supplier.Name : null
            })
            .OrderByDescending(d => d.DeliveryDate)
            .ToListAsync();

        return Ok(data);
    }

    // GET: api/Deliveries/5
    [HttpGet("{id}")]
    public async Task<ActionResult<DeliveryDto>> GetDelivery(int id)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.Supplier)
            .Where(d => d.DeliveryId == id)
            .Select(d => new DeliveryDto
            {
                DeliveryId = d.DeliveryId,
                DeliveryDate = d.DeliveryDate,
                Status = d.Status,
                SupplierId = d.SupplierId,
                SupplierName = d.Supplier != null ? d.Supplier.Name : null
            })
            .FirstOrDefaultAsync();

        if (delivery == null) return NotFound();

        return Ok(delivery);
    }

    // POST: api/Deliveries
    [HttpPost]
    public async Task<ActionResult<DeliveryDto>> CreateDelivery(DeliveryCreateDto dto)
    {
        // Проверка существования поставщика
        bool supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierId == dto.SupplierId);
        if (!supplierExists)
            return BadRequest($"Поставщик с ID {dto.SupplierId} не существует.");

        var delivery = new Delivery
        {
            DeliveryDate = dto.DeliveryDate,
            Status = dto.Status,
            SupplierId = dto.SupplierId
        };

        _context.Deliveries.Add(delivery);
        await _context.SaveChangesAsync();

        // Формируем ответ
        var resultDto = new DeliveryDto
        {
            DeliveryId = delivery.DeliveryId,
            DeliveryDate = delivery.DeliveryDate,
            Status = delivery.Status,
            SupplierId = delivery.SupplierId,
            // Подгружаем имя для ответа, если нужно, или оставляем null т.к. только создали
            SupplierName = (await _context.Suppliers.FindAsync(dto.SupplierId))?.Name
        };

        return CreatedAtAction(nameof(GetDelivery), new { id = delivery.DeliveryId }, resultDto);
    }

    // PUT: api/Deliveries/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDelivery(int id, DeliveryCreateDto dto)
    {
        var delivery = await _context.Deliveries.FindAsync(id);
        if (delivery == null) return NotFound();

        bool supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierId == dto.SupplierId);
        if (!supplierExists)
            return BadRequest($"Поставщик с ID {dto.SupplierId} не существует.");

        delivery.Status = dto.Status;
        delivery.DeliveryDate = dto.DeliveryDate;
        delivery.SupplierId = dto.SupplierId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Deliveries/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDelivery(int id)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.SupplyItems)
            .FirstOrDefaultAsync(d => d.DeliveryId == id);

        if (delivery == null) return NotFound();

        // Логика как у друга: нельзя удалять, если есть зависимые записи (запчасти)
        if (delivery.SupplyItems.Any())
            return BadRequest("Нельзя удалить поставку — в ней зарегистрированы запчасти.");

        _context.Deliveries.Remove(delivery);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}