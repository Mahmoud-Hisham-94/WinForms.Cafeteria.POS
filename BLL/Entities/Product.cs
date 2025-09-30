using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Title { get; set; }
        public decimal CostPerItem { get; set; }
        public decimal PricePerItem { get; set; }

        public string Category { get; set; }
        public int Quantity { get; set; }

        public override string ToString()
        {
            return $"{Title} - {CostPerItem} - {PricePerItem} - {Category} - {Quantity}";
        }
    }
}
