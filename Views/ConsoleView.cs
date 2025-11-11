using System;
using System.Globalization;
using MonProjet.Services.Implementations;

namespace MonProjet.Views
{
    public class ConsoleView
    {
        private readonly CategoryService _categoryService;
        private readonly ProductService _productService;

        public ConsoleView(CategoryService categoryService, ProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
        }

        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                Console.Write("Choix: ");
                var rawInput = Console.ReadLine();
                var input = ParseChoice(rawInput);
                Console.WriteLine();
                switch (input)
                {
                    case "1":
                        AddCategory();
                        PromptContinueAndClear();
                        break;
                    case "2":
                        ListCategories();
                        PromptContinueAndClear();
                        break;
                    case "3":
                        AddProduct();
                        PromptContinueAndClear();
                        break;
                    case "4":
                        ListProducts();
                        PromptContinueAndClear();
                        break;
                    case "5":
                        ListProductsByCategory();
                        PromptContinueAndClear();
                        break;
                    case "6":
                        ShowMostExpensiveProduct();
                        PromptContinueAndClear();
                        break;
                    case "7":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Commande inconnue. Réessayez.");
                        PromptContinueAndClear();
                        break;
                }
                Console.WriteLine();
            }
        }

        private void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("===== Menu =====");
            Console.WriteLine("1. Ajouter Categorie");
            Console.WriteLine("2. Liste Categorie");
            Console.WriteLine("3. Ajouter Produit");
            Console.WriteLine("4. Lister Produit");
            Console.WriteLine("5. Lister les produits par catégorie");
            Console.WriteLine("6. Produit le plus cher");
            Console.WriteLine("7. Quitter");
        }

        private string? ParseChoice(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            // Trim leading spaces
            raw = raw.TrimStart();
            // If input starts with a digit sequence, extract it (accept e.g. "4.", "4. Text", "4 Text")
            int i = 0;
            while (i < raw.Length && char.IsDigit(raw[i])) i++;
            if (i == 0) return raw; // no leading digit, return as is (will be treated as unknown)
            return raw.Substring(0, i);
        }

        private void PromptContinueAndClear()
        {
            Console.WriteLine();
            Console.Write("Appuyez sur Entrée pour continuer...");
            Console.ReadLine();
            Console.Clear();
        }

        private void AddCategory()
        {
            Console.Write("Libelle catégorie: ");
            var libelle = Console.ReadLine() ?? string.Empty;
            var cat = _categoryService.AddCategory(libelle);
            Console.WriteLine($"Catégorie ajoutée (Id={cat.Id}, Libelle={cat.Libelle})");
        }

        private void ListCategories()
        {
            Console.WriteLine("Liste des catégories:");
            foreach (var c in _categoryService.GetAll())
            {
                Console.WriteLine($"Id: {c.Id} - {c.Libelle}");
            }
        }

        private void AddProduct()
        {
            Console.Write("Libelle produit: ");
            var libelle = Console.ReadLine() ?? string.Empty;

            Console.Write("Prix: ");
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var prix))
            {
                Console.WriteLine("Prix invalide.");
                return;
            }

            Console.Write("Quantité en stock: ");
            if (!int.TryParse(Console.ReadLine(), out var qte))
            {
                Console.WriteLine("Quantité invalide.");
                return;
            }

            Console.WriteLine("Choisissez une catégorie par Id:");
            foreach (var c in _categoryService.GetAll())
            {
                Console.WriteLine($"{c.Id}: {c.Libelle}");
            }

            if (!int.TryParse(Console.ReadLine(), out var catId))
            {
                Console.WriteLine("Id catégorie invalide.");
                return;
            }

            try
            {
                var p = _productService.AddProduct(libelle, prix, qte, catId);
                Console.WriteLine($"Produit ajouté (Id={p.Id}, Libelle={p.Libelle})");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erreur: {ex.Message}");
            }
        }

        private void ListProducts()
        {
            Console.WriteLine("Liste des produits:");
            foreach (var p in _productService.GetAll())
            {
                var cat = p.Categorie != null ? p.Categorie.Libelle : "(aucune)";
                Console.WriteLine($"Id: {p.Id} - {p.Libelle} - Prix: {p.Prix:0.00} - Qte: {p.QteEnStock} - Catégorie: {cat} - Montant en stock: {p.MontantEnStock:0.00}");
            }
        }

        private void ListProductsByCategory()
        {
            Console.WriteLine("Choisissez une catégorie par Id:");
            foreach (var c in _categoryService.GetAll())
            {
                Console.WriteLine($"{c.Id}: {c.Libelle}");
            }

            if (!int.TryParse(Console.ReadLine(), out var catId))
            {
                Console.WriteLine("Id catégorie invalide.");
                return;
            }

            var items = _productService.GetByCategory(catId);
            Console.WriteLine($"Produits pour la catégorie {catId}:");
            foreach (var p in items)
            {
                Console.WriteLine($"Id: {p.Id} - {p.Libelle} - Prix: {p.Prix:0.00} - Qte: {p.QteEnStock} - Montant: {p.MontantEnStock:0.00}");
            }
        }

        private void ShowMostExpensiveProduct()
        {
            var p = _productService.GetMostExpensive();
            if (p == null)
            {
                Console.WriteLine("Aucun produit disponible.");
                return;
            }
            var cat = p.Categorie != null ? p.Categorie.Libelle : "(aucune)";
            Console.WriteLine($"Produit le plus cher: Id: {p.Id} - {p.Libelle} - Prix: {p.Prix:0.00} - Catégorie: {cat}");
        }
    }
}
