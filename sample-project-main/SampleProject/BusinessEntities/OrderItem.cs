using System;

namespace BusinessEntities
{
    public class OrderItem
    {
        private Guid _productId;
        private int _quantity;

        public OrderItem(Guid productId, int quantity)
        {
            SetProductId(productId);
            SetQuantity(quantity);
        }

        public Guid ProductId
        {
            get => _productId;
            private set => _productId = value;
        }

        public int Quantity
        {
            get => _quantity;
            private set => _quantity = value;
        }

        public void SetProductId(Guid productId)
        {
            if (productId == Guid.Empty)
            {
                throw new ArgumentException("ProductId was not provided.", nameof(productId));
            }
            _productId = productId;
        }

        public void SetQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException("Quantity must be greater than zero.");
            }
            _quantity = quantity;
        }
    }
}
