using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence.Repositories;

public class InventoryMovementRepository : IInventoryMovementRepository
{
    private readonly InventoryDbContext _context;

    public InventoryMovementRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(InventoryMovement movement)
    {
        await _context.InventoryMovements.AddAsync(movement);
    }

    public async Task<IReadOnlyCollection<InventoryMovement>> GetByProductIdAsync(Guid productId)
    {
        return await _context.InventoryMovements
            .Where(x => x.ProductId == productId)
            .AsNoTracking()
            .ToListAsync();
    }
}