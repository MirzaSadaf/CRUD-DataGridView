using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryOOP
{
    partial class InventoryForm
    {
        private IContainer components;
        private BindingSource productBindingSource;
        private Label lblId;
        private TextBox txtId;
        private Label lblName;
        private TextBox txtName;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblQty;
        private NumericUpDown nudQty;
        private Label lblType;
        private RadioButton rdoGeneral;
        private RadioButton rdoPerishable;
        private Label lblExpiry;
        private DateTimePicker dtpExpiry;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvProducts;
        private Label lblTotal;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            productBindingSource = new BindingSource(components);
            SuspendLayout();
            ClientSize = new Size(980, 545);
            lblId = new Label();
            lblId.Name = "lblId";
            lblId.Location = new Point(18, 19);
            lblId.Size = new Size(90, 23);
            lblId.Text = "Product ID";
            Controls.Add(lblId);

            txtId = new TextBox();
            txtId.Name = "txtId";
            txtId.Location = new Point(110, 16);
            txtId.Size = new Size(160, 24);
            Controls.Add(txtId);

            lblName = new Label();
            lblName.Name = "lblName";
            lblName.Location = new Point(294, 19);
            lblName.Size = new Size(60, 23);
            lblName.Text = "Name";
            Controls.Add(lblName);

            txtName = new TextBox();
            txtName.Name = "txtName";
            txtName.Location = new Point(355, 16);
            txtName.Size = new Size(252, 24);
            Controls.Add(txtName);

            lblPrice = new Label();
            lblPrice.Name = "lblPrice";
            lblPrice.Location = new Point(18, 56);
            lblPrice.Size = new Size(90, 23);
            lblPrice.Text = "Price";
            Controls.Add(lblPrice);

            nudPrice = new NumericUpDown();
            nudPrice.Name = "nudPrice";
            nudPrice.Location = new Point(110, 53);
            nudPrice.Size = new Size(160, 24);
            nudPrice.DecimalPlaces = 2;
            nudPrice.Maximum = 1000000000m;
            Controls.Add(nudPrice);

            lblQty = new Label();
            lblQty.Name = "lblQty";
            lblQty.Location = new Point(294, 56);
            lblQty.Size = new Size(90, 23);
            lblQty.Text = "Quantity";
            Controls.Add(lblQty);

            nudQty = new NumericUpDown();
            nudQty.Name = "nudQty";
            nudQty.Location = new Point(375, 53);
            nudQty.Size = new Size(150, 24);
            nudQty.Maximum = 1000000000m;
            Controls.Add(nudQty);

            lblType = new Label();
            lblType.Name = "lblType";
            lblType.Location = new Point(18, 93);
            lblType.Size = new Size(90, 23);
            lblType.Text = "Type";
            Controls.Add(lblType);

            rdoGeneral = new RadioButton();
            rdoGeneral.Name = "rdoGeneral";
            rdoGeneral.Location = new Point(110, 89);
            rdoGeneral.Size = new Size(90, 24);
            rdoGeneral.Text = "General";
            rdoGeneral.Checked = true;
            Controls.Add(rdoGeneral);

            rdoPerishable = new RadioButton();
            rdoPerishable.Name = "rdoPerishable";
            rdoPerishable.Location = new Point(204, 89);
            rdoPerishable.Size = new Size(110, 24);
            rdoPerishable.Text = "Perishable";
            Controls.Add(rdoPerishable);

            lblExpiry = new Label();
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Location = new Point(326, 93);
            lblExpiry.Size = new Size(90, 23);
            lblExpiry.Text = "Expiry date";
            Controls.Add(lblExpiry);

            dtpExpiry = new DateTimePicker();
            dtpExpiry.Name = "dtpExpiry";
            dtpExpiry.Location = new Point(421, 89);
            dtpExpiry.Size = new Size(186, 25);
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Enabled = false;
            Controls.Add(dtpExpiry);

            btnAdd = new Button();
            btnAdd.Name = "btnAdd";
            btnAdd.Location = new Point(18, 132);
            btnAdd.Size = new Size(95, 32);
            btnAdd.Text = "Add";
            Controls.Add(btnAdd);

            btnUpdate = new Button();
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Location = new Point(123, 132);
            btnUpdate.Size = new Size(95, 32);
            btnUpdate.Text = "Update";
            Controls.Add(btnUpdate);

            btnDelete = new Button();
            btnDelete.Name = "btnDelete";
            btnDelete.Location = new Point(228, 132);
            btnDelete.Size = new Size(95, 32);
            btnDelete.Text = "Delete";
            Controls.Add(btnDelete);

            btnClear = new Button();
            btnClear.Name = "btnClear";
            btnClear.Location = new Point(333, 132);
            btnClear.Size = new Size(95, 32);
            btnClear.Text = "Clear";
            Controls.Add(btnClear);

            lblSearch = new Label();
            lblSearch.Name = "lblSearch";
            lblSearch.Location = new Point(18, 187);
            lblSearch.Size = new Size(125, 23);
            lblSearch.Text = "Search ID/name";
            Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Name = "txtSearch";
            txtSearch.Location = new Point(151, 183);
            txtSearch.Size = new Size(310, 24);
            Controls.Add(txtSearch);

            dgvProducts = new DataGridView();
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Location = new Point(18, 220);
            dgvProducts.Size = new Size(944, 265);
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.MultiSelect = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(dgvProducts);

            lblTotal = new Label();
            lblTotal.Name = "lblTotal";
            lblTotal.Location = new Point(18, 502);
            lblTotal.Size = new Size(500, 28);
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(lblTotal);
            btnAdd.Click += Add_Click;
            btnUpdate.Click += Update_Click;
            btnDelete.Click += Delete_Click;
            btnClear.Click += Clear_Click;
            dgvProducts.CellClick += Grid_CellClick;
            txtSearch.TextChanged += SearchChanged;
            rdoPerishable.CheckedChanged += TypeChanged;
            Load += Form_Load;
            MinimumSize = new Size(730, 460);
            Text = "Lab 06 - Product Inventory";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
