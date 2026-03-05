using Inventory.Application.DTOs;

namespace Inventory.Application.Services
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(CreateProductRequest request);

        Task UpdateAsync(Guid id, UpdateProductRequest request);

        Task DeleteAsync(Guid id);
        //agregamos paginacion 
        Task<PagedResult<ProductDto>> GetAllAsync(ProductQueryParameters parameters);

        Task<ProductDto?> GetByIdAsync(Guid id);
    }
}
