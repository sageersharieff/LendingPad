using BusinessEntities;
using Common;
using Core.Factories;
using Core.Services.Users;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Core.Services.Products
{
    [AutoRegister]
    public class CreateProductService : ICreateProductService
    {
        private readonly IUpdateProductService _updateProductService;

        private readonly IIdObjectFactory<Product> _productFactory;

        private readonly IProductRepository _productRepository;

        public CreateProductService(IIdObjectFactory<Product> productFactory, IUpdateProductService updateProductService, IProductRepository productRepository)
        {
            _productFactory = productFactory;
            _productRepository = productRepository;
            _updateProductService = updateProductService;
        }

        public Product Create(Guid id, string name, string description, decimal price)
        {
            // check if provided id already exists
            var productExists = _productRepository.Get(id);

            if (productExists != null)
            {
                throw new ArgumentOutOfRangeException(nameof(name), "Product already exists.");
            }

            var product = _productFactory.Create(id);

            _updateProductService.Update(product, name, description, price);

            _productRepository.Save(product);
            
            return product;
        }

    }
}
