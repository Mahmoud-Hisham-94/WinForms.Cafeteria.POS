namespace Cafeteria
{
    partial class CreateEditProduct
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCost = new TextBox();
            label2 = new Label();
            comboBox1 = new ComboBox();
            btnCancel = new Button();
            btnSave = new Button();
            txtQuantity = new TextBox();
            txtCategory = new TextBox();
            txtTitle = new TextBox();
            txtPrice = new TextBox();
            lblPrice = new Label();
            lblQuantity = new Label();
            lblCategory = new Label();
            lblTitle = new Label();
            lblCE = new Label();
            SuspendLayout();
            // 
            // txtCost
            // 
            txtCost.Location = new Point(226, 149);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(296, 27);
            txtCost.TabIndex = 27;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(129, 156);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 26;
            label2.Text = "Cost";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(386, 257);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(136, 28);
            comboBox1.TabIndex = 25;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(386, 370);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(136, 44);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(226, 370);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(137, 44);
            btnSave.TabIndex = 23;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(226, 313);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(296, 27);
            txtQuantity.TabIndex = 22;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(226, 257);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(137, 27);
            txtCategory.TabIndex = 21;
            txtCategory.TextChanged += txtCategory_TextChanged;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(226, 102);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(296, 27);
            txtTitle.TabIndex = 20;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(226, 205);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(296, 27);
            txtPrice.TabIndex = 19;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(129, 208);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(41, 20);
            lblPrice.TabIndex = 18;
            lblPrice.Text = "Price";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(129, 313);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(65, 20);
            lblQuantity.TabIndex = 17;
            lblQuantity.Text = "Quantity";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(129, 256);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(69, 20);
            lblCategory.TabIndex = 16;
            lblCategory.Text = "Category";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(129, 102);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(38, 20);
            lblTitle.TabIndex = 15;
            lblTitle.Text = "Title";
            // 
            // lblCE
            // 
            lblCE.BorderStyle = BorderStyle.Fixed3D;
            lblCE.Font = new Font("Segoe UI Variable Text", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCE.Location = new Point(12, 9);
            lblCE.Name = "lblCE";
            lblCE.Size = new Size(673, 65);
            lblCE.TabIndex = 14;
            lblCE.Text = "Create Product";
            lblCE.TextAlign = ContentAlignment.MiddleCenter;
            lblCE.Click += label1_Click;
            // 
            // CreateEditProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(697, 495);
            Controls.Add(txtCost);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtQuantity);
            Controls.Add(txtCategory);
            Controls.Add(txtTitle);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(lblQuantity);
            Controls.Add(lblCategory);
            Controls.Add(lblTitle);
            Controls.Add(lblCE);
            Name = "CreateEditProduct";
            Text = "CreateEditProduct";
            Load += CreateEditProduct_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCost;
        private Label label2;
        private ComboBox comboBox1;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtQuantity;
        private TextBox txtCategory;
        private TextBox txtTitle;
        private TextBox txtPrice;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblCategory;
        private Label lblTitle;
        private Label lblCE;
    }
}