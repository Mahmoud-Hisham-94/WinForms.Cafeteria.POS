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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cafeteria
{
    public partial class Cashier : Form
    {
        private CartItemList cart = new CartItemList();

        private void PrintOrderReceipt(string FolderPath, Order order, CartItemList cart)
        {


            StringBuilder receipt = new StringBuilder();
            receipt.AppendLine("====== RECEIPT ======");
            receipt.AppendLine($"Order Date: {order.OrderDate}");
            receipt.AppendLine("----------------------");
            receipt.AppendLine("                      ");
            foreach (var item in cart)
            {
                OrderDetail orderDetail = new OrderDetail();
                receipt.AppendLine($"ProductId: {item.ProductId}, \nTitle: {item.Title}, \nQuantity: {item.Quantity}, \nPrice Per Item: {item.PricePerItem} L . E, \nTotal Price: {item.PricePerItem * item.Quantity} L . E");
                receipt.AppendLine("----------------------");

                orderDetail.OrderId = order.OrderId;
                orderDetail.ProductId = item.ProductId;
                orderDetail.Quantity = item.Quantity;
                orderDetail.PricePerItem = item.PricePerItem;
                orderDetail.TotalPrice = item.PricePerItem * item.Quantity;
                OrderItemManager.InsertOrderItem(orderDetail);

            }
            receipt.AppendLine("                      ");
            receipt.AppendLine("====== END RECEIPT ======");

            // Create unique file name using timestamp
            string fileName = $"Receipt_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            if (!Directory.Exists(FolderPath))
            {
                Directory.CreateDirectory(FolderPath);
            }
            string filePath = Path.Combine(FolderPath, fileName);
            File.WriteAllText(filePath, receipt.ToString());
            MessageBox.Show($"Receipt saved to {filePath}");


        }
        public Cashier()
        {
            InitializeComponent();
        }
        private void RefreshCartGrid()
        {
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = cart;

            //// Deselect any selected rows
            //dataGridView2.ClearSelection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView2.SelectedRows[0];

                if (selectedRow.Cells["ProductId"].Value != null &&
                    int.TryParse(selectedRow.Cells["ProductId"].Value.ToString(), out int productId))
                {
                    // Remove item from the cart list by matching ProductId
                    cart.RemoveAll(item => item.ProductId == productId);
                    lblTotalPrice.Text = $"{cart.Sum(c => c.Total)} L . E";
                    // Refresh the cart DataGridView
                    RefreshCartGrid();
                }
                else
                {
                    MessageBox.Show("Unable to determine selected product.");
                }
            }
            else
            {
                MessageBox.Show("Please select a product to remove from the cart.");
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Cashier_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = ProductManager.GetAllCategories();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = ProductManager.GetAllProducts();
        }

        private void btnAddCheckout_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView1.SelectedRows[0];

                int productId = (int)selectedRow.Cells["ProductId"].Value;

                // Check if item already exists in cart
                var existingItem = cart.FirstOrDefault(item => item.ProductId == productId);
                if (existingItem != null)
                {
                    MessageBox.Show("This product is already in the cart.");
                    return;
                }

                // Create product and cart item
                Product selectedProduct = new Product()
                {
                    ProductId = productId,
                    Title = selectedRow.Cells["Title"].Value?.ToString() ?? string.Empty,
                    CostPerItem = selectedRow.Cells["CostPerItem"].Value != null ? (decimal)selectedRow.Cells["CostPerItem"].Value : 0,
                    PricePerItem = selectedRow.Cells["PricePerItem"].Value != null ? (decimal)selectedRow.Cells["PricePerItem"].Value : 0,
                    Category = selectedRow.Cells["Category"].Value?.ToString() ?? string.Empty,
                    Quantity = selectedRow.Cells["Quantity"].Value != null ? (int)selectedRow.Cells["Quantity"].Value : 0
                };

                CartItem cartItem = new CartItem
                {
                    ProductId = selectedProduct.ProductId,
                    Title = selectedProduct.Title,
                    PricePerItem = selectedProduct.PricePerItem,
                    CostPerItem = selectedProduct.CostPerItem,
                    Quantity = 1
                };

                cart.Add(cartItem);
                lblTotalPrice.Text = $"{cart.Sum(c => c.Total)} L . E"; // Update total price label
                RefreshCartGrid();
            }
            else
            {
                MessageBox.Show("Please select a product to add to the cart.");
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView2.SelectedRows[0];
                int productId = (int)selectedRow.Cells["ProductId"].Value;
                var cartItem = cart.FirstOrDefault(c => c.ProductId == productId);
                if (cartItem != null)
                {
                    cartItem.Quantity++;
                    lblTotalPrice.Text = $"{cart.Sum(c => c.Total)} L . E"; // Update total price label
                    RefreshCartGrid();
                }
            }
            else
            {
                MessageBox.Show("Please select a product to increase quantity.");
            }
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView2.SelectedRows[0];
                int productId = (int)selectedRow.Cells["ProductId"].Value;
                var cartItem = cart.FirstOrDefault(c => c.ProductId == productId);
                if (cartItem != null && cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                    lblTotalPrice.Text = $"{cart.Sum(c => c.Total)} L . E";
                    RefreshCartGrid();
                }
                else
                {
                    MessageBox.Show("Quantity cannot be less than 1.");
                }
            }
            else
            {
                MessageBox.Show("Please select a product to decrease quantity.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string FolderPath = @"C:\\Receipts";

            var result = MessageBox.Show("Continue and Confirm Order?",
                                             "Confirm Order",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                Order order = new Order
                {
                    OrderDate = DateTime.Now,
                    TotalPrice = cart.Sum(c => c.Total),
                    TotalCost = cart.Sum(c => c.Cost),
                };
                order.OrderId = OrderManager.InsertOrder(order);
                foreach (var item in cart)
                {
                    Product product = ProductManager.GetProductById(item.ProductId);
                    if (product != null && (product.Quantity >= item.Quantity))
                    {
                        product.Quantity -= item.Quantity;
                        ProductManager.UpdateProductQuantity(product);
                    }


                }
                PrintOrderReceipt(FolderPath, order, cart);// print & save to DB

                // Clear the cart after order is placed
                cart.Clear();
                RefreshCartGrid();
                lblTotalPrice.Text = "0.00 L . E";

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = ProductManager.GetAllProducts();
            }
            else
            {
                MessageBox.Show("Order cancelled.");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string? selectedCategory = comboBox1.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedCategory))
                {
                    // Filter products by the selected category
                    var filteredProducts = ProductManager.GetProductsByCategory(selectedCategory);
                    dataGridView1.DataSource = filteredProducts;
                }
            }
        }
    }
}


