using System;
using BusinessEntities;
using Newtonsoft.Json;

namespace WebApi.Models.Orders
{
    public class OrderItemData
    {
        public OrderItemData(OrderItem item, Product product)
        {
            ProductId = item.ProductId;
            Quantity = item.Quantity;
            ProductName = product?.Name;
            UnitPrice = product?.Price ?? 0m;
            LineTotal = UnitPrice * Quantity;
        }

        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal { get; set; }
    }
}
