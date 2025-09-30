namespace Cafeteria
{
    partial class Cashier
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
            dataGridView1 = new DataGridView();
            dataGridView2 = new DataGridView();
            label1 = new Label();
            btnAddCheckout = new Button();
            textBox1 = new TextBox();
            button2 = new Button();
            label2 = new Label();
            lblTotalPrice = new Label();
            btnPlus = new Button();
            btnMinus = new Button();
            button1 = new Button();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(29, 122);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(633, 508);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // dataGridView2
            // 
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.BackgroundColor = Color.Linen;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(679, 122);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(644, 462);
            dataGridView2.TabIndex = 1;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // label1
            // 
            label1.Font = new Font("Agency FB", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 20);
            label1.Name = "label1";
            label1.Size = new Size(1294, 48);
            label1.TabIndex = 2;
            label1.Text = "Cafeteria";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // btnAddCheckout
            // 
            btnAddCheckout.Location = new Point(29, 87);
            btnAddCheckout.Name = "btnAddCheckout";
            btnAddCheckout.Size = new Size(162, 29);
            btnAddCheckout.TabIndex = 3;
            btnAddCheckout.Text = "Add To Checkout";
            btnAddCheckout.UseVisualStyleBackColor = true;
            btnAddCheckout.Click += btnAddCheckout_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(370, 87);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(292, 29);
            textBox1.TabIndex = 4;
            // 
            // button2
            // 
            button2.Location = new Point(679, 87);
            button2.Name = "button2";
            button2.Size = new Size(156, 29);
            button2.TabIndex = 5;
            button2.Text = "Delete From Checkout";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(679, 606);
            label2.Name = "label2";
            label2.Size = new Size(119, 35);
            label2.TabIndex = 6;
            label2.Text = "Total Price:";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Agency FB", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.Location = new Point(795, 611);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(79, 28);
            lblTotalPrice.TabIndex = 7;
            lblTotalPrice.Text = "0.00 L . E";
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.RoyalBlue;
            btnPlus.ForeColor = SystemColors.ControlLightLight;
            btnPlus.Location = new Point(858, 87);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(40, 29);
            btnPlus.TabIndex = 8;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.Crimson;
            btnMinus.Cursor = Cursors.Hand;
            btnMinus.ForeColor = Color.Transparent;
            btnMinus.Location = new Point(907, 87);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(40, 29);
            btnMinus.TabIndex = 9;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += btnMinus_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Font = new Font("Agency FB", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(1141, 595);
            button1.Name = "button1";
            button1.Size = new Size(182, 46);
            button1.TabIndex = 10;
            button1.Text = "Confirm Order";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(213, 87);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 30);
            comboBox1.TabIndex = 11;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Cashier
            // 
            AutoScaleDimensions = new SizeF(7F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1335, 654);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(btnMinus);
            Controls.Add(btnPlus);
            Controls.Add(lblTotalPrice);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(btnAddCheckout);
            Controls.Add(label1);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Font = new Font("Agency FB", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "Cashier";
            Text = "Cashier";
            Load += Cashier_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private Label label1;
        private Button btnAddCheckout;
        private TextBox textBox1;
        private Button button2;
        private Label label2;
        private Label lblTotalPrice;
        private Button btnPlus;
        private Button btnMinus;
        private Button button1;
        private ComboBox comboBox1;
    }
}