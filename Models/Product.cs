using System;

namespace ECommerceApp.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public string Category { get; private set; }
        public bool IsActive { get; private set; } = true;

        public Product(int id, string name, decimal price, int stock, string category)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || name.Length > 100)
                throw new ArgumentException("Nome deve ter entre 3 e 100 caracteres.");
            if (price < 0)
                throw new ArgumentException("Preço não pode ser negativo.");
            if (stock < 0)
                throw new ArgumentException("Estoque não pode ser negativo.");

            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
        }

        public void Update(string name, decimal price, int stock, string category)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || name.Length > 100)
                throw new ArgumentException("Nome deve ter entre 3 e 100 caracteres.");
            if (price < 0)
                throw new ArgumentException("Preço não pode ser negativo.");
            if (stock < 0)
                throw new ArgumentException("Estoque não pode ser negativo.");
            if (IsActive && stock == 0)
                throw new InvalidOperationException("Não é permitido atualizar produto ativo com estoque = 0.");

            Name = name;
            Price = price;
            Stock = stock;
            Category = category;
        }
    }
}
