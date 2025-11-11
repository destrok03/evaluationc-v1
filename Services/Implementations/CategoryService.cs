using System.Collections.Generic;
using MonProjet.Entities;
using MonProjet.Repositories;

namespace MonProjet.Services.Implementations
{
    public class CategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public Category AddCategory(string libelle)
        {
            var cat = new Category { Libelle = libelle };
            return _repo.Add(cat);
        }

        public IEnumerable<Category> GetAll()
        {
            return _repo.GetAll();
        }

        public Category? GetById(int id) => _repo.GetById(id);
    }
}
