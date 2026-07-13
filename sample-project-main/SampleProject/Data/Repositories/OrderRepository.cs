using BusinessEntities;
using Common;
using Data.Indexes;
using Raven.Client;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{
    [AutoRegister]
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        private readonly IDocumentSession _documentSession;

        public OrderRepository(IDocumentSession documentSession) : base(documentSession)
        {
            _documentSession = documentSession;
        }

        public IEnumerable<Order> GetByUser(Guid? userId = null)
        {
            var query = _documentSession.Advanced.DocumentQuery<Order, OrdersListIndex>();

            if (userId != null)
            {
                query = query.WhereEquals("UserId", userId.Value);
            }

            return query.ToList();
        }

        public void DeleteAll()
        {
            base.DeleteAll<OrdersListIndex>();
        }
    }
}
