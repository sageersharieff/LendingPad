using BusinessEntities;
using Common;
using Data.Indexes;
using Raven.Client;
using Raven.Client.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Data.Repositories
{
    [AutoRegister]
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly IDocumentSession _documentSession;

        private readonly IProductRepository _productRepository;
        public ProductRepository(IDocumentSession documentSession, IProductRepository productRepository) : base(documentSession) 
        {
            _documentSession = documentSession;
            _productRepository = productRepository;
        }

        public IEnumerable<Product> Get(string name = null, string description = null, decimal price)
        {
            var query = _documentSession.Advanced.DocumentQuery<Product, ProductsListIndex>();

            var hasFirstParameter = false;

            if (name != null)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                else
                {
                    hasFirstParameter = true;
                }
                query = query.Where($"Name:*{name}*");
            }

            if (price != null)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                query = query.WhereEquals("Price", price);
            }

            return query.ToList();
        }

        public IEnumerable<Product> GetProductById(int id)
        {
            var product = _productRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return Enumerable.Empty<Product>();
            }

            return product;
        }

        public void DeleteProductById(int id)
        {
            var product = _productRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

            if (product != null)
            {
                _productRepository.Delete(product);
            }
        }

        public void DeleteAllProducts()
        {
            base.DeleteAll<ProductsListIndex>();
        }

        public IEnumerable<Product> GetProductsByFilter(string filterBy)
        {

        }
    }
}
