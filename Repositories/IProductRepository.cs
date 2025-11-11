using System.Collections.Generic;
using MonProjet.Entities;

namespace MonProjet.Repositories
{
    public interface IProductRepository
    {
        Product Add(Product product);
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        IEnumerable<Product> GetByCategoryId(int categoryId);
        Product? GetMostExpensive();
    }
}
