using Inventory.Domain.Entities;

namespace Inventory.Domain.Interfaces;

public interface IInventoryMovementRepository
{
    Task AddAsync(InventoryMovement movement);

    Task<IReadOnlyCollection<InventoryMovement>> GetByProductIdAsync(Guid productId);
}