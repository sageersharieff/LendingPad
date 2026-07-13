using BusinessEntities;
using Common;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Services.Orders
{
    [AutoRegister]
    public class UpdateOrderService : IUpdateOrderService
    {
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;

        public UpdateOrderService(IUserRepository userRepository, IProductRepository productRepository)
        {
            _userRepository = userRepository;
            _productRepository = productRepository;
        }

        public void Update(Order order, Guid userId, IEnumerable<OrderItem> items)
        {
            var user = _userRepository.Get(userId);
            if (user == null)
            {
                throw new ArgumentException($"User '{userId}' does not exist.", nameof(userId));
            }

            var itemsList = (items ?? Enumerable.Empty<OrderItem>()).ToList();
            if (itemsList.Count == 0)
            {
                throw new ArgumentException("Order must contain at least one product.", nameof(items));
            }

            foreach (var item in itemsList)
            {
                var product = _productRepository.Get(item.ProductId);
                if (product == null)
                {
                    throw new ArgumentException($"Product '{item.ProductId}' does not exist.", nameof(items));
                }
            }

            order.SetUserId(userId);
            order.SetItems(itemsList);
        }
    }
}
