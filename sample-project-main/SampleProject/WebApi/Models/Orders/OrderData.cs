using System;
using System.Collections.Generic;
using System.Linq;
using BusinessEntities;
using Newtonsoft.Json;

namespace WebApi.Models.Orders
{
    public class OrderData : IdObjectData
    {
        public OrderData(Order order, IDictionary<Guid, Product> products) : base(order)
        {
            UserId = order.UserId;
            CreatedDate = order.CreatedDate;
            Items = order.Items
                          .Select(i => new OrderItemData(i, products != null && products.TryGetValue(i.ProductId, out var product) ? product : null))
                          .ToList();
            Total = Items.Sum(i => i.LineTotal);
        }

        public Guid UserId { get; set; }
        public DateTime CreatedDate { get; set; }
        public IEnumerable<OrderItemData> Items { get; set; }

        public decimal Total { get; set; }
    }
}
