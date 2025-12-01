using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CafeOrderManager
{
    public class OrderManager
    {
        private readonly List<Order> orders = new List<Order>();

        public IReadOnlyList<Order> Orders => orders;

        public void Add(Order order)
        {
            orders.Add(order);
        }

        public void RemoveById(int id)
        {
            var existing = orders.FirstOrDefault(o => o.Id == id);
            if (existing != null)
                orders.Remove(existing);
        }

        public IEnumerable<Order> Search(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return orders;

            text = text.Trim().ToLowerInvariant();

            return orders.Where(o =>
                (o.ItemName != null && o.ItemName.ToLowerInvariant().Contains(text)) ||
                o.Id.ToString().Contains(text));
        }

        public decimal GetTotalRevenue()
        {
            return orders.Sum(o => o.TotalAmount);
        }

        public void Clear()
        {
            orders.Clear();
        }

        public int GetNextId()
        {
            if (orders.Count == 0)
                return 1;

            return orders.Max(o => o.Id) + 1;
        }

        public void SaveToFile(string path)
        {
            var lines = orders.Select(o => o.ToFileLine()).ToArray();
            File.WriteAllLines(path, lines);
        }

        public void LoadFromFile(string path)
        {
            orders.Clear();

            if (!File.Exists(path))
                return;

            var lines = File.ReadAllLines(path);
            foreach (var line in lines)
            {
                if (Order.TryParse(line, out var order))
                    orders.Add(order);
            }
        }
    }
}
