using System.Linq;
using BusinessEntities;
using Raven.Client.Indexes;

namespace Data.Indexes
{
    public class OrdersListIndex : AbstractIndexCreationTask<Order>
    {
        public OrdersListIndex()
        {
            Map = orders => from order in orders
                            select new
                            {
                                UserId = order.UserId,
                                CreatedDate = order.CreatedDate
                            };
        }
    }
}
