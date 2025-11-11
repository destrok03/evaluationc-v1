using System.Collections.Generic;
using System.Linq;
using MonProjet.Entities;
using MonProjet.Repositories;

namespace MonProjet.Repositories.Implementations
{
    public class InMemoryCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _items = new();
        private int _nextId = 1;

        public Category Add(Category category)
        {
            category.Id = _nextId++;
            _items.Add(category);
            return category;
        }

        public IEnumerable<Category> GetAll()
        {
            return _items.ToList();
        }

        public Category? GetById(int id)
        {
            return _items.FirstOrDefault(c => c.Id == id);
        }
    }
}
