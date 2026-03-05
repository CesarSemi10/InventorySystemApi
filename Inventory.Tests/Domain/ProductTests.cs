using Inventory.Domain.Entities;
using Inventory.Domain.Exceptions;
using FluentAssertions;

namespace Inventory.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Should_Create_Product()
    {
        var product = new Product(
            "Laptop",
            "Gaming laptop",
            1500
        );

        product.Name.Should().Be("Laptop");
        product.Price.Should().Be(1500);
        product.Stock.Should().Be(0);
    }

    [Fact]
    public void Should_Add_Stock()
    {
        var product = new Product("Mouse", "Gaming mouse", 50);

        product.AddStock(10);

        product.Stock.Should().Be(10);
    }

    [Fact]
    public void Should_Remove_Stock()
    {
        var product = new Product("Keyboard", "Mechanical keyboard", 100);

        product.AddStock(20);

        product.RemoveStock(5);

        product.Stock.Should().Be(15);
    }

    [Fact]
    public void Should_Throw_Exception_When_Stock_Is_Insufficient()
    {
        var product = new Product("Monitor", "4k Monitor", 800);

        Action action = () => product.RemoveStock(10);

        action.Should().Throw<DomainException>();
    }
}