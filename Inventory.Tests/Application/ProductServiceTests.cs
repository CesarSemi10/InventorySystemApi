using Inventory.Application.DTOs;
using Inventory.Application.UseCases;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using FluentAssertions;
using Moq;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Inventory.Tests.Application;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IMapper> _mapper;
    private readonly Mock<ILogger<ProductService>> _logger;

    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _productRepository = new Mock<IProductRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _mapper = new Mock<IMapper>();
        _logger = new Mock<ILogger<ProductService>>();

        _service = new ProductService(
            _productRepository.Object,
            _unitOfWork.Object,
            _logger.Object,
            _mapper.Object
        );
    }

    [Fact]
    public async Task Should_Create_Product()
    {
        var request = new CreateProductRequest
        {
            Name = "Laptop",
            Description = "Gaming",
            Price = 2000
        };

        var product = new Product("Laptop", "Gaming", 2000);

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = "Laptop",
            Description = "Gaming",
            Price = 2000,
            Stock = 0
        };

        _mapper.Setup(x => x.Map<Product>(request)).Returns(product);
        _mapper.Setup(x => x.Map<ProductDto>(product)).Returns(productDto);

        var result = await _service.CreateAsync(request);

        result.Name.Should().Be("Laptop");

        _productRepository.Verify(x => x.AddAsync(It.IsAny<Product>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(default), Times.Once);
    }
}