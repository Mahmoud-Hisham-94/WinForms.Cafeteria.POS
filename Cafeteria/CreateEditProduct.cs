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
    public partial class CreateEditProduct : Form
    {
        private Product? editingProduct; // Declare the field as nullable to fix CS8618.

        public CreateEditProduct()
        {
            InitializeComponent();
        }

        public CreateEditProduct(Product editingProduct)
        {
            InitializeComponent(); // Ensure InitializeComponent is called in this constructor.
            this.editingProduct = editingProduct; // Assign the parameter to the field.
            lblCE.Text = "Edit Product";
            txtTitle.Text = editingProduct.Title;
            txtCost.Text = editingProduct.CostPerItem.ToString("F2");
            txtPrice.Text = editingProduct.PricePerItem.ToString("F2");
            txtCategory.Text = editingProduct.Category;
            txtQuantity.Text = editingProduct.Quantity.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Product addProduct = new Product();
            // Validate no empty fields.
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtCost.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            addProduct.Title = txtTitle.Text;
            addProduct.CostPerItem = decimal.Parse(txtCost.Text);
            addProduct.PricePerItem = decimal.Parse(txtPrice.Text);
            addProduct.Category = txtCategory.Text;
            addProduct.Quantity = int.Parse(txtQuantity.Text);

            if (editingProduct == null)
            {
                lblCE.Text = "Create Product";
                ProductManager.Insert(addProduct);
                MessageBox.Show("Product Added Successfully");
            }
            else
            {
                lblCE.Text = "Edit Product";
                addProduct.ProductId = editingProduct.ProductId;
                ProductManager.Update(addProduct);
                MessageBox.Show("Product Updated Successfully");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CreateEditProduct_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = ProductManager.GetAllCategories();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                txtCategory.Text = comboBox1.SelectedItem.ToString();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void txtCategory_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
