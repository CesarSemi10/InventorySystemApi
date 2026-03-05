using Inventory.Application.DTOs;
using Inventory.Application.Services;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using AutoMapper;

namespace Inventory.Application.UseCases;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    //agregamos en serilog
    private readonly ILogger<ProductService> _logger;
    //agregamos en mapper
    private readonly IMapper _mapper;

    public ProductService(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ILogger<ProductService> logger,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        _logger.LogInformation("Creating product {Name}", request.Name);

        var product = _mapper.Map<Product>(request);

        await _productRepository.AddAsync(product);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Product created with Id {Id}", product.Id);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock
        };
    }

    public async Task UpdateAsync(Guid id, UpdateProductRequest request)
    {

        _logger.LogInformation("Creating product {id}", id);

        var product = await _productRepository.GetByIdAsync(id);

        if (product is null)
            throw new Exception("Product not found");

        product.Update(
            request.Name,
            request.Description,
            request.Price
        );

        _logger.LogInformation("Product update with Id {Id}", product.Id);

        _productRepository.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {

        _logger.LogInformation("Deleting product {id}", id);

        var product = await _productRepository.GetByIdAsync(id);

        if (product is null)
            throw new Exception("Product not found");

        _logger.LogInformation("Product delete with Id {Id}", product.Id);

        _productRepository.Delete(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<PagedResult<ProductDto>> GetAllAsync(ProductQueryParameters parameters)
    {
        var products = await _productRepository.GetAllAsync();

        var query = products.AsQueryable();

        // FILTER
        if (!string.IsNullOrWhiteSpace(parameters.Name))
        {
            query = query.Where(x =>
                x.Name.ToLower().Contains(parameters.Name.ToLower()));
        }

        // SORT
        if (!string.IsNullOrWhiteSpace(parameters.SortBy))
        {
            if (parameters.SortBy.ToLower() == "price")
            {
                query = parameters.Desc
                    ? query.OrderByDescending(x => x.Price)
                    : query.OrderBy(x => x.Price);
            }

            if (parameters.SortBy.ToLower() == "name")
            {
                query = parameters.Desc
                    ? query.OrderByDescending(x => x.Name)
                    : query.OrderBy(x => x.Name);
            }
        }

        var totalCount = query.Count();

        // PAGINATION
        var items = query
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToList();

        var result = _mapper.Map<IReadOnlyCollection<ProductDto>>(items);

        return new PagedResult<ProductDto>
        {
            Items = result,
            TotalCount = totalCount,
            Page = parameters.Page,
            PageSize = parameters.PageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("GetById product {id}", id);

        var product = await _productRepository.GetByIdAsync(id);

        if (product is null)
            return null;

        _logger.LogInformation("Product GetById with Id {Id}", product.Id);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock
        };

        
    }
}