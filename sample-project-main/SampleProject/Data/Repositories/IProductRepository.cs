using System.Collections.Generic;
using BusinessEntities;

namespace Data.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        IEnumerable<Product> Get(string name = null, string description = null, decimal? price = null);
        IEnumerable<Product> GetProductsByFilter(string filterBy);
        void DeleteAll();
    }
}
