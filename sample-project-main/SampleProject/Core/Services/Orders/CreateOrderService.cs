using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;
using System;
using System.Collections.Generic;

namespace Core.Services.Orders
{
    [AutoRegister]
    public class CreateOrderService : ICreateOrderService
    {
        private readonly IUpdateOrderService _updateOrderService;

        private readonly IIdObjectFactory<Order> _orderFactory;

        private readonly IOrderRepository _orderRepository;

        public CreateOrderService(IIdObjectFactory<Order> orderFactory, IOrderRepository orderRepository, IUpdateOrderService updateOrderService)
        {
            _orderFactory = orderFactory;
            _orderRepository = orderRepository;
            _updateOrderService = updateOrderService;
        }

        public Order Create(Guid id, Guid userId, IEnumerable<OrderItem> items)
        {
            // check if provided id already exists
            var orderExists = _orderRepository.Get(id);

            if (orderExists != null)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Order already exists.");
            }

            var order = _orderFactory.Create(id);

            _updateOrderService.Update(order, userId, items);

            _orderRepository.Save(order);

            return order;
        }
    }
}
