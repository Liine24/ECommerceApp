using System;
using System.Collections.Generic;
using System.Linq;
using ECommerceApp.Models;

namespace ECommerceApp.Repository
{
    public class InMemoryRepository
    {
        private readonly List<Product> _products = new List<Product>();

        public void Add(Product product)
        {
            if (_products.Any(p => p.Id == product.Id))
                throw new InvalidOperationException("Já existe um produto com esse Id.");
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null)
                throw new InvalidOperationException("Produto não encontrado.");
            existing.Update(product.Name, product.Price, product.Stock, product.Category);
        }

        public bool Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                return true;
            }
            return false;
        }

        public IEnumerable<Product> GetAll()
        {
            return _products.OrderBy(p => p.Name).ToList();
        }

        public Product GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Product> GetByCategory(string category)
        {
            return _products
                .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Name)
                .ToList();
        }
    }
}
