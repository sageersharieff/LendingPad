using BusinessEntities;
using Common;
using Data.Indexes;
using Raven.Client;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{
    [AutoRegister]
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly IDocumentSession _documentSession;

        public ProductRepository(IDocumentSession documentSession) : base(documentSession)
        {
            _documentSession = documentSession;
        }

        public IEnumerable<Product> Get(string name = null, string description = null, decimal? price = null)
        {
            var query = _documentSession.Advanced.DocumentQuery<Product, ProductsListIndex>();

            var hasFirstParameter = false;

            if (name != null)
            {
                query = query.Where($"Name:*{name}*");
                hasFirstParameter = true;
            }

            if (description != null)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                else
                {
                    hasFirstParameter = true;
                }
                query = query.Where($"Description:*{description}*");
            }

            if (price != null)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                query = query.WhereEquals("Price", price.Value);
            }

            return query.ToList();
        }

        public IEnumerable<Product> GetProductsByFilter(string filterBy)
        {
            if (string.IsNullOrWhiteSpace(filterBy))
            {
                return new List<Product>();
            }

            var query = _documentSession.Advanced.DocumentQuery<Product, ProductsListIndex>();

            query = query.Where($"Name:*{filterBy}*").OrElse().Where($"Description:*{filterBy}*");

            return query.ToList();
        }

        public void DeleteAll()
        {
            base.DeleteAll<ProductsListIndex>();
        }
    }
}
