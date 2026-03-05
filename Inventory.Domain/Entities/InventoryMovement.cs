using Inventory.Domain.Enums;
using Inventory.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public class InventoryMovement
    {
        public Guid Id { get; private set; }

        public Guid ProductId { get; private set; }

        public MovementType Type { get; private set; }

        public int Quantity { get; private set; }

        public DateTime Date { get; private set; }

        private InventoryMovement() { }

        public InventoryMovement(Guid productId, MovementType type, int quantity)
        {
            if (productId == Guid.Empty)
                throw new DomainException("ProductId is required");

            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            Id = Guid.NewGuid();
            ProductId = productId;
            Type = type;
            Quantity = quantity;
            Date = DateTime.UtcNow;
        }
    }
}
