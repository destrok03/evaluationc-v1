using System.Collections.Generic;
using System.Linq;
using MonProjet.Entities;
using MonProjet.Repositories;

namespace MonProjet.Repositories.Implementations
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _items = new();
        private int _nextId = 1;

        public Product Add(Product product)
        {
            product.Id = _nextId++;
            _items.Add(product);
            return product;
        }

        public IEnumerable<Product> GetAll()
        {
            return _items.ToList();
        }

        public Product? GetById(int id)
        {
            return _items.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Product> GetByCategoryId(int categoryId)
        {
            return _items.Where(p => p.Categorie != null && p.Categorie.Id == categoryId).ToList();
        }

        public Product? GetMostExpensive()
        {
            return _items.OrderByDescending(p => p.Prix).FirstOrDefault();
        }
    }
}
