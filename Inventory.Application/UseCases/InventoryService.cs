using Inventory.Application.DTOs;
using Inventory.Application.Services;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Domain.Interfaces;

namespace Inventory.Application.UseCases;

public class InventoryService : IInventoryService
{
    private readonly IProductRepository _productRepository;
    private readonly IInventoryMovementRepository _movementRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(
        IProductRepository productRepository,
        IInventoryMovementRepository movementRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _movementRepository = movementRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task AddStockAsync(StockRequest request)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product is null)
            throw new Exception("Product not found");

        product.AddStock(request.Quantity);

        var movement = new InventoryMovement(
            product.Id,
            MovementType.In,
            request.Quantity
        );

        await _movementRepository.AddAsync(movement);

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveStockAsync(StockRequest request)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product is null)
            throw new Exception("Product not found");

        product.RemoveStock(request.Quantity);

        var movement = new InventoryMovement(
            product.Id,
            MovementType.Out,
            request.Quantity
        );

        await _movementRepository.AddAsync(movement);

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }
}