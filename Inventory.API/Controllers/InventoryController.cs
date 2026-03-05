using Inventory.Application.DTOs;
using Inventory.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpPost("add-stock")]
    public async Task<IActionResult> AddStock(StockRequest request)
    {
        await _inventoryService.AddStockAsync(request);

        return Ok();
    }

    [HttpPost("remove-stock")]
    public async Task<IActionResult> RemoveStock(StockRequest request)
    {
        await _inventoryService.RemoveStockAsync(request);

        return Ok();
    }
}