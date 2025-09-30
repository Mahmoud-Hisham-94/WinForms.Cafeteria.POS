using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class OrderItemManager
    {
        static DBManager db = new DBManager();

        public static int InsertOrderItem(OrderDetail orderDetail)
        {
            string cmdText = $"INSERT INTO OrderDetails (OrderId, ProductId, Quantity, PricePerItem, TotalPrice) " +
                             $"VALUES ({orderDetail.OrderId}, {orderDetail.ProductId}, {orderDetail.Quantity}, {orderDetail.PricePerItem}, {orderDetail.TotalPrice})";

            return db.ExecutionNonQuery(cmdText);
        }


    }
}
