using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class OrderManager
    {
        static DBManager db = new DBManager();

        //    Cashier in the Checkout

        //public static List<Order> GetAllOrders()
        //{
        //    string cmdText = "SELECT * FROM Orders";
        //    var dt = db.GetAllTable(cmdText);
        //    List<Order> orders = new List<Order>();
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        Order order = new Order
        //        {
        //            OrderId = Convert.ToInt32(row["OrderId"]),
        //            OrderDate = Convert.ToDateTime(row["OrderDate"]),
        //            TotalPrice = Convert.ToDecimal(row["TotalPrice"]),
        //            TotalCost = Convert.ToDecimal(row["TotalCost"]),
        //            Items = new List<CartItem>() // Assuming you will populate this later
        //        };
        //        orders.Add(order);
        //    }
        //    return orders;
        //}

        public static decimal GetTotalNetProfit()
        {
            var orders = GetAllOrders();
            decimal netProfit = orders.Sum(o => o.NetProfit);
            return netProfit;
        }
        public static int InsertOrder(Order order)
        {
            string cmdText = $"INSERT INTO Orders (OrderDate, TotalCost, TotalPrice) VALUES ('{order.OrderDate}', {order.TotalCost}, {order.TotalPrice})";
            return db.ExecutionNonQuery(cmdText);
        }

        public static List<Order> GetAllOrders()
        {
            string cmdText = "SELECT * FROM Orders";
            var dt = db.GetAllTable(cmdText);
            List<Order> orders = ConvertFromDataTableToOrderList(dt);
            
            return orders;
        }

        internal static List<Order> ConvertFromDataTableToOrderList(DataTable dt)
        {
            List<Order> allOrders = new List<Order>();
            foreach (DataRow row in dt.Rows)
            {
                allOrders.Add(ConvertFromDataRowToOrder(row));
            }
            return allOrders;
        }

        internal static Order ConvertFromDataRowToOrder(DataRow dr)
        {
            Order order = new Order();
            int.TryParse(dr["OrderId"]?.ToString() ?? "-1", out int orderId);
            order.OrderId = orderId;
            DateTime.TryParse(dr["OrderDate"]?.ToString() ?? "ND", out DateTime orderDate);
            order.OrderDate = orderDate;
            decimal.TryParse(dr["TotalCost"]?.ToString() ?? "0", out decimal cost);
            order.TotalCost = cost;

            decimal.TryParse(dr["TotalPrice"]?.ToString() ?? "0", out decimal price);
            order.TotalPrice = price;

            return order;
        }
    }
}
