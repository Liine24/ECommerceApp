using System;
using ECommerceApp.Models;
using ECommerceApp.Repository;

namespace ECommerceApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var repo = new InMemoryRepository();

            var p1 = new Product(1, "Notebook", 3500.00m, 10, "Eletrônicos");
            var p2 = new Product(2, "Smartphone", 2500.00m, 5, "Eletrônicos");
            var p3 = new Product(3, "Livro C#", 120.00m, 20, "Livros");

            repo.Add(p1);
            repo.Add(p2);
            repo.Add(p3);

            Console.WriteLine("Produtos cadastrados:");
            foreach (var p in repo.GetAll())
                Console.WriteLine($"{p.Id} - {p.Name} - {p.Price:C} - Estoque: {p.Stock}");

            Console.WriteLine("\nAtualizando produto...");
            repo.Update(new Product(2, "Smartphone Pro", 3200.00m, 8, "Eletrônicos"));

            Console.WriteLine("\nRemovendo produto...");
            bool removed = repo.Delete(3);
            Console.WriteLine($"Produto removido? {removed}");

            var search = repo.GetById(1);
            Console.WriteLine($"\nBusca por ID=1: {search?.Name}");

            Console.WriteLine("\nBusca por categoria Eletrônicos:");
            foreach (var p in repo.GetByCategory("Eletrônicos"))
                Console.WriteLine($"{p.Id} - {p.Name}");
        }
    }
}
