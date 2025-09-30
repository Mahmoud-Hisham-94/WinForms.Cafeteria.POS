using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string? Title { get; set; }
        public decimal PricePerItem { get; set; }
        public decimal CostPerItem { get; set; }
        public int Quantity { get; set; }

        public decimal Total => PricePerItem * Quantity;
        public decimal Cost => CostPerItem * Quantity;
        public decimal NetProfit => Total - Cost;
        override public string ToString()
        {
            return $"{ProductId} - {Title} - {PricePerItem} - {Quantity} - {Total}";
        }
    }
}
