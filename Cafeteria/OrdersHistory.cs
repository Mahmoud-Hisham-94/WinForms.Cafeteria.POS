using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafeteria
{
    public partial class OrdersHistory : Form
    {
        public OrdersHistory()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
                var orders =OrderManager.GetAllOrders();
                dataGridView1.DataSource = orders;
        }

        private void OrdersHistory_Load(object sender, EventArgs e)
        {
            var orders = OrderManager.GetAllOrders();
            dataGridView1.DataSource = orders;
        }
    }
}
