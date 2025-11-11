using MonProjet.Views;
using MonProjet.Repositories.Implementations;
using MonProjet.Services.Implementations;

internal class Program
{
	private static void Main(string[] args)
	{
		// repositories (in-memory)
		var categoryRepo = new InMemoryCategoryRepository();
		var productRepo = new InMemoryProductRepository();

		// services
		var categoryService = new CategoryService(categoryRepo);
		var productService = new ProductService(productRepo, categoryRepo);

		// view
		var view = new ConsoleView(categoryService, productService);
		view.Run();
	}
}
