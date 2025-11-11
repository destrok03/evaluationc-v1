using System.Collections.Generic;
using MonProjet.Entities;
using MonProjet.Repositories;

namespace MonProjet.Services.Implementations
{
    public class ProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductService(IProductRepository productRepo, ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public Product AddProduct(string libelle, decimal prix, int qteEnStock, int categorieId)
        {
            var cat = _categoryRepo.GetById(categorieId);
            if (cat == null)
            {
                throw new System.ArgumentException("Catégorie introuvable");
            }

            var product = new Product
            {
                Libelle = libelle,
                Prix = prix,
                QteEnStock = qteEnStock,
                Categorie = cat
            };

            return _productRepo.Add(product);
        }

        public IEnumerable<Product> GetAll() => _productRepo.GetAll();

        public IEnumerable<Product> GetByCategory(int categoryId) => _productRepo.GetByCategoryId(categoryId);

        public Product? GetMostExpensive() => _productRepo.GetMostExpensive();
    }
}
