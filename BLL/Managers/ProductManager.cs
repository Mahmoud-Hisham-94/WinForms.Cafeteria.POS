using DAL;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class ProductManager
    {

        static DBManager db = new DBManager();

        // Read Collection of Product
        // Select
        public static ProductList GetAllProducts()
        {
            DataTable dt = db.GetAllTable("SELECT * FROM Products");
            var result = ConvertFromDataTableToProductList(dt);
            return result;
        }

        internal static ProductList ConvertFromDataTableToProductList(DataTable dt)
        {
            ProductList allProducts = new ProductList();
            foreach (DataRow row in dt.Rows)
            {
                allProducts.Add(ConvertFromDataRowToProduct(row));
            }
            return allProducts;
        }

        internal static Product ConvertFromDataRowToProduct(DataRow dr)
        {
            Product product = new Product();

            int.TryParse(dr["ProductId"]?.ToString() ?? "-1", out int id);
            product.ProductId = id;

            product.Title = dr["Title"]?.ToString() ?? "ND";

            decimal.TryParse(dr["CostPerItem"]?.ToString() ?? "0", out decimal cost);
            product.CostPerItem = cost;

            decimal.TryParse(dr["PricePerItem"]?.ToString() ?? "0", out decimal price);
            product.PricePerItem = price;

            product.Category = dr["Category"]?.ToString() ?? "ND";

            int.TryParse(dr["Quantity"]?.ToString() ?? "-1", out int quantity);
            product.Quantity = quantity;

            return product;
        }

        //Create
        // Insert
        public static Product Insert(Product Product)
        {
            db.ExecutionNonQuery($"INSERT INTO Products (Title,CostPerItem,PricePerItem,Category,Quantity)Values('{Product.Title}',{Product.CostPerItem},{Product.PricePerItem},'{Product.Category}',{Product.Quantity})");
            return Product;
        }

        // Update
        public static Product Update(Product Product)
        {
            db.ExecutionNonQuery($"Update Products Set Title='{Product.Title}',CostPerItem={Product.CostPerItem},PricePerItem={Product.PricePerItem},Category='{Product.Category}',Quantity={Product.Quantity} Where ProductId = {Product.ProductId}");
            return Product;
        }

        public static Product Delete(Product Product)
        {
            db.ExecutionNonQuery($"DELETE FROM Products Where ProductId={Product.ProductId}");
            return Product;
        }


        public static List<string> GetAllCategories()
        {
            DataTable dt = db.GetAllTable("SELECT DISTINCT Category FROM Products");
            List<string> categories = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                string category = row["Category"]?.ToString() ?? "ND";
                if (!string.IsNullOrEmpty(category) && !categories.Contains(category))
                {
                    categories.Add(category);
                }
            }
            return categories;
        }

        public static ProductList GetProductsByCategory(string? selectedCategory)
        {
            selectedCategory = selectedCategory.Trim();
            DataTable dt = db.GetAllTable($"SELECT * FROM Products Where Category = '{selectedCategory}'");
            ProductList products = new ProductList();
            products = ConvertFromDataTableToProductList(dt);
            return products;
        }

        public static Product GetProductById(int product)
        {
            DataTable dt = db.GetAllTable($"SELECT * FROM Products WHERE ProductId = {product}");
            if (dt.Rows.Count > 0)
            {
                return ConvertFromDataRowToProduct(dt.Rows[0]);
            }
            return null;
        }

        public static int UpdateProductQuantity(Product product)
        {
            return db.ExecutionNonQuery($"UPDATE Products SET Quantity = {product.Quantity} WHERE ProductId = {product.ProductId}");
        }
    }
}
