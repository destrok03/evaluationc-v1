using System.Collections.Generic;
using MonProjet.Entities;

namespace MonProjet.Repositories
{
    public interface ICategoryRepository
    {
        Category Add(Category category);
        IEnumerable<Category> GetAll();
        Category? GetById(int id);
    }
}
