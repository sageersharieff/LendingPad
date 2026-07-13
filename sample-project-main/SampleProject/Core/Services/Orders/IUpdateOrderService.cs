using System.Collections.Generic;
using System;
using BusinessEntities;

namespace Core.Services.Orders
{
    public interface IUpdateOrderService
    {
        void Update(Order order, Guid userId, IEnumerable<OrderItem> items);
    }
}
