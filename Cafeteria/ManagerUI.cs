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
    public partial class ManagerUI : Form
    {
        public ManagerUI()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            CreateEditProduct form = new CreateEditProduct();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var productList = ProductManager.GetAllProducts();
                dataGridView1.DataSource = productList;
            }


        }

        private void ManagerUI_Load(object sender, EventArgs e)
        {
            // load all products into the DataGridView
            comboBox2.DataSource = ProductManager.GetAllCategories();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = ProductManager.GetAllProducts();

            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem != null)
            {
                string? selectedCategory = comboBox2.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedCategory))
                {
                    // Filter products by the selected category
                    var filteredProducts = ProductManager.GetProductsByCategory(selectedCategory);
                    dataGridView1.DataSource = filteredProducts;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Are you sure you want to delete this product?",
                                             "Confirm Delete",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    // Get the selected product
                    var selectedRow = dataGridView1.SelectedRows[0];
                    var productId = (int)selectedRow.Cells["ProductId"].Value;
                    // Create a Product object to delete
                    Product productToDelete = new Product { ProductId = productId };
                    // Call the Delete method
                    ProductManager.Delete(productToDelete);
                    // Refresh the DataGridView
                    var productList = ProductManager.GetAllProducts();
                    dataGridView1.DataSource = productList;
                    MessageBox.Show("Product deleted successfully.");
                }
            }
            else
            {
                MessageBox.Show("No Rows Were Selected For The Delete.");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("No Rows Were Selected For The Edit.");
                return;
            }

            var selectedRow = dataGridView1.SelectedRows[0];
            Product selectedProduct = new Product()
            {
                ProductId = (int)selectedRow.Cells["ProductId"].Value,
                Title = selectedRow.Cells["Title"].Value?.ToString() ?? string.Empty,
                CostPerItem = selectedRow.Cells["CostPerItem"].Value != null ? (decimal)selectedRow.Cells["CostPerItem"].Value : 0,
                PricePerItem = selectedRow.Cells["PricePerItem"].Value != null ? (decimal)selectedRow.Cells["PricePerItem"].Value : 0,
                Category = selectedRow.Cells["Category"].Value?.ToString() ?? string.Empty,
                Quantity = selectedRow.Cells["Quantity"].Value != null ? (int)selectedRow.Cells["Quantity"].Value : 0
            };


            // Open the CreateEditProduct form in edit mode
            CreateEditProduct editForm = new CreateEditProduct(selectedProduct);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // After editing, refresh the DataGridView
                var productList = ProductManager.GetAllProducts();
                dataGridView1.DataSource = productList;
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            decimal totalNetProfit = OrderManager.GetTotalNetProfit();
            MessageBox.Show($"Total Net Profit = {totalNetProfit}");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OrdersHistory ordersHistoryForm = new OrdersHistory();
            ordersHistoryForm.ShowDialog();
        }

       
    }
}
