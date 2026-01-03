using AutoPartsWarehouse.Controllers;
using AutoPartsWarehouse.Data;
using AutoPartsWarehouse.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AutoPartsWarehouse.Tests;

public class WarehouseControllerTests
{
    private AppDbContext GetInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var context = new AppDbContext(options);
        SeedData(context);
        return context;
    }

    private void SeedData(AppDbContext context)
    {
        if (context.Suppliers.Any()) return;

        context.Suppliers.Add(new Supplier { SupplierId = 1, Name = "Test Supplier", Contacts = "Test", Rating = 5 });
        context.Deliveries.Add(new Delivery { DeliveryId = 1, Status = "Pending", SupplierId = 1, DeliveryDate = DateTime.Now });
        context.Deliveries.Add(new Delivery { DeliveryId = 2, Status = "Done", SupplierId = 1, DeliveryDate = DateTime.Now.AddDays(-1) });

        context.SaveChanges();
    }

    // --- ГРУППА 1: GET ALL (5 тестов) ---

    [Fact]
    public async Task GetDeliveries_ReturnsOkResult()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDeliveries();
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetDeliveries_ReturnsListOfDtos()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDeliveries();
        var okResult = result.Result as OkObjectResult;
        Assert.IsAssignableFrom<IEnumerable<DeliveryDto>>(okResult.Value);
    }

    [Fact]
    public async Task GetDeliveries_ReturnsCorrectCount()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDeliveries();
        var okResult = result.Result as OkObjectResult;
        var list = okResult.Value as IEnumerable<DeliveryDto>;
        Assert.Equal(2, list.Count());
    }

    [Fact]
    public async Task GetDeliveries_ContainsCorrectSupplierName()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDeliveries();
        var okResult = result.Result as OkObjectResult;
        var list = okResult.Value as IEnumerable<DeliveryDto>;
        Assert.Contains(list, d => d.SupplierName == "Test Supplier");
    }

    [Fact]
    public async Task GetDeliveries_SortedByDateDescending() // Проверка сортировки (если она есть)
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDeliveries();
        var okResult = result.Result as OkObjectResult;
        var list = (okResult.Value as IEnumerable<DeliveryDto>).ToList();
        // У нас сортировка может быть в коде контроллера, если нет - тест пройдет или упадет
        // В прошлом коде была .OrderByDescending(d => d.DeliveryDate)
        Assert.True(list[0].DeliveryDate >= list[1].DeliveryDate);
    }

    // --- ГРУППА 2: GET BY ID (5 тестов) ---

    [Fact]
    public async Task GetDelivery_ExistingId_ReturnsOk()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDelivery(1);
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetDelivery_ExistingId_ReturnsCorrectDto()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDelivery(1);
        var okResult = result.Result as OkObjectResult;
        var dto = Assert.IsType<DeliveryDto>(okResult.Value);
        Assert.Equal(1, dto.DeliveryId);
    }

    [Fact]
    public async Task GetDelivery_ExistingId_HasStatus()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDelivery(1);
        var okResult = result.Result as OkObjectResult;
        var dto = okResult.Value as DeliveryDto;
        Assert.Equal("Pending", dto.Status);
    }

    [Fact]
    public async Task GetDelivery_ExistingId_HasSupplierName()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDelivery(1);
        var okResult = result.Result as OkObjectResult;
        var dto = okResult.Value as DeliveryDto;
        Assert.Equal("Test Supplier", dto.SupplierName);
    }

    [Fact]
    public async Task GetDelivery_NonExistingId_ReturnsNotFound()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.GetDelivery(999);
        Assert.IsType<NotFoundResult>(result.Result);
    }

    // --- ГРУППА 3: CREATE (8 тестов) ---

    [Fact]
    public async Task CreateDelivery_ValidData_ReturnsCreatedAtAction()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "New", SupplierId = 1, DeliveryDate = DateTime.Now };
        var result = await controller.CreateDelivery(dto);
        Assert.IsType<CreatedAtActionResult>(result.Result);
    }

    [Fact]
    public async Task CreateDelivery_ValidData_ReturnsCreatedDto()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "New", SupplierId = 1, DeliveryDate = DateTime.Now };
        var result = await controller.CreateDelivery(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsType<DeliveryDto>(createdResult.Value);
    }

    [Fact]
    public async Task CreateDelivery_ValidData_AssignsNewId()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "New", SupplierId = 1, DeliveryDate = DateTime.Now };
        var result = await controller.CreateDelivery(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var item = createdResult.Value as DeliveryDto;
        Assert.True(item.DeliveryId > 0);
    }

    [Fact]
    public async Task CreateDelivery_ValidData_SetsCorrectStatus()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "UniqueStatus", SupplierId = 1, DeliveryDate = DateTime.Now };
        var result = await controller.CreateDelivery(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var item = createdResult.Value as DeliveryDto;
        Assert.Equal("UniqueStatus", item.Status);
    }

    [Fact]
    public async Task CreateDelivery_ValidData_SetsCorrectSupplierId()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "New", SupplierId = 1, DeliveryDate = DateTime.Now };
        var result = await controller.CreateDelivery(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var item = createdResult.Value as DeliveryDto;
        Assert.Equal(1, item.SupplierId);
    }

    [Fact]
    public async Task CreateDelivery_ValidData_SavesToDatabase()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "DB Check", SupplierId = 1, DeliveryDate = DateTime.Now };
        await controller.CreateDelivery(dto);

        Assert.Equal(3, context.Deliveries.Count()); // Было 2, стало 3
    }

    [Fact]
    public async Task CreateDelivery_InvalidSupplier_ReturnsBadRequest()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "Bad", SupplierId = 999, DeliveryDate = DateTime.Now };
        var result = await controller.CreateDelivery(dto);
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task CreateDelivery_InvalidSupplier_DoesNotSaveToDb()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "Bad", SupplierId = 999, DeliveryDate = DateTime.Now };
        await controller.CreateDelivery(dto);
        Assert.Equal(2, context.Deliveries.Count());
    }

    // --- ГРУППА 4: UPDATE (7 тестов) ---

    [Fact]
    public async Task UpdateDelivery_ValidData_ReturnsNoContent()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "Updated", SupplierId = 1, DeliveryDate = DateTime.Now };
        var result = await controller.UpdateDelivery(1, dto);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateDelivery_ValidData_UpdatesStatus()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "Changed", SupplierId = 1, DeliveryDate = DateTime.Now };
        await controller.UpdateDelivery(1, dto);

        var updated = await context.Deliveries.FindAsync(1);
        Assert.Equal("Changed", updated.Status);
    }

    [Fact]
    public async Task UpdateDelivery_ValidData_UpdatesDate()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var newDate = DateTime.Now.AddYears(1);
        var dto = new DeliveryCreateDto { Status = "Pending", SupplierId = 1, DeliveryDate = newDate };
        await controller.UpdateDelivery(1, dto);

        var updated = await context.Deliveries.FindAsync(1);
        Assert.Equal(newDate, updated.DeliveryDate);
    }

    [Fact]
    public async Task UpdateDelivery_NonExistingId_ReturnsNotFound()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "Ghost", SupplierId = 1, DeliveryDate = DateTime.Now };
        var result = await controller.UpdateDelivery(999, dto);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateDelivery_InvalidSupplier_ReturnsBadRequest()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "Bad", SupplierId = 999, DeliveryDate = DateTime.Now };
        var result = await controller.UpdateDelivery(1, dto);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateDelivery_InvalidSupplier_DoesNotUpdateDb()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var originalStatus = context.Deliveries.Find(1).Status;

        var dto = new DeliveryCreateDto { Status = "New Status", SupplierId = 999, DeliveryDate = DateTime.Now };
        await controller.UpdateDelivery(1, dto);

        // Перезагрузка контекста не нужна, т.к. InMemory отслеживает изменения
        Assert.Equal(originalStatus, context.Deliveries.Find(1).Status);
    }

    [Fact]
    public async Task UpdateDelivery_ValidData_DoesNotChangeId()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var dto = new DeliveryCreateDto { Status = "CheckId", SupplierId = 1, DeliveryDate = DateTime.Now };
        await controller.UpdateDelivery(1, dto);

        var updated = await context.Deliveries.FindAsync(1);
        Assert.Equal(1, updated.DeliveryId);
    }

    // --- ГРУППА 5: DELETE (5 тестов) ---

    [Fact]
    public async Task DeleteDelivery_ExistingId_ReturnsNoContent()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.DeleteDelivery(1);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteDelivery_ExistingId_RemovesFromDb()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        await controller.DeleteDelivery(1);
        Assert.Null(await context.Deliveries.FindAsync(1));
    }

    [Fact]
    public async Task DeleteDelivery_ExistingId_DecreasesCount()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        await controller.DeleteDelivery(1);
        Assert.Equal(1, context.Deliveries.Count());
    }

    [Fact]
    public async Task DeleteDelivery_NonExistingId_ReturnsNotFound()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        var controller = new DeliveriesController(context);
        var result = await controller.DeleteDelivery(999);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteDelivery_WithSupplyItems_ReturnsBadRequest()
    {
        using var context = GetInMemoryContext(Guid.NewGuid().ToString());
        // Добавляем запись с дочерними элементами
        context.Deliveries.Add(new Delivery { DeliveryId = 3, SupplierId = 1, Status = "With Items" });
        context.SupplyItems.Add(new SupplyItem { SupplyItemId = 1, DeliveryId = 3, PartName = "Part", Quantity = 1, Price = 10 });
        context.SaveChanges();

        var controller = new DeliveriesController(context);
        var result = await controller.DeleteDelivery(3);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}