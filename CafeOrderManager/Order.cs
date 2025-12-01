using System;
using System.Globalization;

namespace CafeOrderManager
{
    public class Order
    {
        public int Id { get; }
        public string ItemName { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }
        public DateTime CreatedAt { get; }
        public decimal TotalAmount => Quantity * UnitPrice;

        public Order(int id, string itemName, int quantity, decimal unitPrice, DateTime createdAt)
        {
            Id = id;
            ItemName = itemName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            CreatedAt = createdAt;
        }

        public override string ToString()
        {
            return $"{Id} | {ItemName} x{Quantity} | {TotalAmount:C2}";
        }

        public string ToFileLine()
        {
            var safeName = ItemName?.Replace(";", ",") ?? string.Empty;
            return string.Join(";", Id, CreatedAt.ToString("o"), safeName, Quantity, UnitPrice.ToString(CultureInfo.InvariantCulture));
        }

        public static bool TryParse(string line, out Order order)
        {
            order = null;
            if (string.IsNullOrWhiteSpace(line))
                return false;

            var parts = line.Split(';');
            if (parts.Length != 5)
                return false;

            if (!int.TryParse(parts[0], out var id))
                return false;

            if (!DateTime.TryParse(parts[1], null, DateTimeStyles.RoundtripKind, out var created))
                return false;

            var name = parts[2];

            if (!int.TryParse(parts[3], out var quantity))
                return false;

            if (!decimal.TryParse(parts[4], NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                return false;

            order = new Order(id, name, quantity, price, created);
            return true;
        }
    }
}
