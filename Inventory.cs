using System;
using System.ComponentModel;
using System.Linq;

namespace InventoryOOP
{
    public class Inventory
    {
        public BindingList<Product> Items { get; } = new BindingList<Product>();
        public Product Find(string id) => Items.FirstOrDefault(p =>
            string.Equals(p.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase));

        public void Add(Product product)
        {
            if (Find(product.Id) != null) throw new InvalidOperationException("This product ID already exists.");
            Items.Add(product);
        }
        public void Update(Product product)
        {
            Product old = Find(product.Id);
            if (old == null) throw new InvalidOperationException("Product was not found.");
            Items[Items.IndexOf(old)] = product;
        }
        public void Remove(string id)
        {
            Product old = Find(id);
            if (old == null) throw new InvalidOperationException("Product was not found.");
            Items.Remove(old);
        }
        public decimal TotalValue => Items.Sum(p => p.StockValue);
    }
}
