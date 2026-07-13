using BusinessEntities;
using Core.Services.Orders;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Models.Orders;

namespace WebApi.Controllers
{
    [RoutePrefix("orders")]
    public class OrderController : BaseApiController
    {
        private readonly ICreateOrderService _createOrderService;
        private readonly IDeleteOrderService _deleteOrderService;
        private readonly IGetOrderService _getOrderService;
        private readonly IUpdateOrderService _updateOrderService;

        private readonly IProductRepository _productRepository;

        public OrderController(
            ICreateOrderService createOrderService,
            IDeleteOrderService deleteOrderService,
            IGetOrderService getOrderService,
            IUpdateOrderService updateOrderService,
            IProductRepository productRepository)
        {
            _createOrderService = createOrderService;
            _deleteOrderService = deleteOrderService;
            _getOrderService = getOrderService;
            _updateOrderService = updateOrderService;
            _productRepository = productRepository;
        }

        private OrderData ToOrderData(Order order)
        {
            var productIds = order.Items.Select(i => i.ProductId).Distinct();

            var products = productIds
                .Select(id => _productRepository.Get(id))
                .Where(product => product != null)
                .ToDictionary(product => product.Id);

            return new OrderData(order, products);
        }

        [Route("{orderId:guid}/create")]
        [HttpPost]
        public HttpResponseMessage CreateOrder(Guid orderId, [FromBody] OrderModel model)
        {
            if (model == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Request body is required.");
            }

            try
            {
                var items = ToOrderItems(model.Items);
                var order = _createOrderService.Create(orderId, model.UserId, items);
                return Found(ToOrderData(order));
            }
            catch (ArgumentException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [Route("{orderId:guid}/update")]
        [HttpPost]
        public HttpResponseMessage UpdateOrder(Guid orderId, [FromBody] OrderModel model)
        {
            if (model == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Request body is required.");
            }

            var order = _getOrderService.GetOrder(orderId);

            if (order == null)
            {
                return DoesNotExist();
            }

            try
            {
                var items = ToOrderItems(model.Items);
                _updateOrderService.Update(order, model.UserId, items);
                return Found(ToOrderData(order));
            }
            catch (ArgumentException ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [Route("{orderId:guid}/delete")]
        [HttpDelete]
        public HttpResponseMessage DeleteOrder(Guid orderId)
        {
            var order = _getOrderService.GetOrder(orderId);
            if (order == null)
            {
                return DoesNotExist();
            }
            _deleteOrderService.Delete(order);
            return Found();
        }

        [Route("{orderId:guid}")]
        [HttpGet]
        public HttpResponseMessage GetOrder(Guid orderId)
        {
            var order = _getOrderService.GetOrder(orderId);
            if (order == null)
            {
                return DoesNotExist();
            }
            return Found(ToOrderData(order));
        }

        [Route("list")]
        [HttpGet]
        public HttpResponseMessage GetOrders(int skip, int take, Guid? userId = null)
        {
            var orders = _getOrderService.GetOrders(userId)
                                       .Skip(skip).Take(take)
                                       .Select(ToOrderData)
                                       .ToList();
            return Found(orders);
        }

        [Route("clear")]
        [HttpDelete]
        public HttpResponseMessage DeleteAllOrders()
        {
            _deleteOrderService.DeleteAll();
            return Found();
        }

        private static IEnumerable<OrderItem> ToOrderItems(IEnumerable<OrderItemModel> items)
        {
            return (items ?? Enumerable.Empty<OrderItemModel>())
                .Select(i => new OrderItem(i.ProductId, i.Quantity))
                .ToList();
        }
    }
}
