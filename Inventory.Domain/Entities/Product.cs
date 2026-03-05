using Inventory.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public DateTime CreatedDate { get; private set; }

        public Product(string name, string description, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name is required");

            if (price <= 0)
                throw new DomainException("Price must be greater than zero");

            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            Stock = 0;
            CreatedDate = DateTime.UtcNow;
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            Stock += quantity;
        }

        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            if (Stock < quantity)
                throw new DomainException("Insufficient stock");

            Stock -= quantity;
        }

        public void Update(string name, string description, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name is required");

            if (price <= 0)
                throw new DomainException("Price must be greater than zero");

            Name = name;
            Description = description;
            Price = price;
        }
    }
}
