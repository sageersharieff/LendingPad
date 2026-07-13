using System;
using System.Collections.Generic;
using BusinessEntities;
using Common;
using Data.Repositories;

namespace Core.Services.Products
{
    [AutoRegister]
    public class GetProductService : IGetProductService
    {
        private readonly IProductRepository _produtRepository;

        public GetProductService(IProductRepository productRepository)
        {
            _produtRepository = productRepository;
        }

        public Product GetProduct(Guid id)
        {
            return _produtRepository.Get(id);
        }

        public IEnumerable<Product> GetProducts(string name, string description, decimal? price)
        {
            return _produtRepository.Get(name, description, price);
        }
    }
}
