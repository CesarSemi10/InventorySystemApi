using Inventory.Application.DTOs;

namespace Inventory.Application.Services
{
    public interface IInventoryService
    {
        Task AddStockAsync(StockRequest request);

        Task RemoveStockAsync(StockRequest request);
    }
}
