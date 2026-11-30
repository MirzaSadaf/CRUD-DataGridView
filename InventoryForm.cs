using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace InventoryOOP
{
    public partial class InventoryForm : Form
    {
        private readonly Inventory inventory = new Inventory();
        public InventoryForm()
        {
            InitializeComponent();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            inventory.Add(new GeneralProduct("P101", "Rice 5kg", 450, 30));
            inventory.Add(new GeneralProduct("P102", "Soybean Oil 2L", 380, 18));
            inventory.Add(new PerishableProduct("P201", "Fresh Milk 1L", 95, 40, DateTime.Today.AddDays(2)));
            inventory.Add(new PerishableProduct("P202", "Bread", 60, 25, DateTime.Today.AddDays(6)));
            productBindingSource.DataSource = inventory.Items;
            dgvProducts.DataSource = productBindingSource;
            dgvProducts.Columns["StockValue"].HeaderText = "Stock value";
            dgvProducts.Columns["FinalPrice"].HeaderText = "Final price";
            dgvProducts.Columns["Name"].FillWeight = 140;
            dgvProducts.Columns["Note"].FillWeight = 240;
            foreach (string column in new[] { "Price", "FinalPrice", "StockValue" })
                dgvProducts.Columns[column].DefaultCellStyle.Format = "N2";
            RefreshView();
            ClearForm();
        }

        private Product ReadProduct()
        {
            if (rdoPerishable.Checked)
                return new PerishableProduct(txtId.Text, txtName.Text, nudPrice.Value, (int)nudQty.Value, dtpExpiry.Value);
            return new GeneralProduct(txtId.Text, txtName.Text, nudPrice.Value, (int)nudQty.Value);
        }

        private void RefreshView()
        {
            string key = txtSearch.Text.Trim();
            productBindingSource.DataSource = key.Length == 0 ? inventory.Items :
                new BindingList<Product>(inventory.Items.Where(p =>
                    p.Name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.Id.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0).ToList());
            lblTotal.Text = "Total stock value: " + inventory.TotalValue.ToString("N2");
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtId.ReadOnly = false;
            txtName.Clear();
            nudPrice.Value = 0;
            nudQty.Value = 0;
            rdoGeneral.Checked = true;
            dtpExpiry.Value = DateTime.Today;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = btnDelete.Enabled = false;
            dgvProducts.ClearSelection();
            txtId.Focus();
        }

        private void ApplyChange(Action change)
        {
            try
            {
                change();
                RefreshView();
                ClearForm();
            }
            catch (ArgumentException ex) { MessageBox.Show(this, ex.Message, "Check your input"); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message, "Inventory"); }
        }

        private void Add_Click(object sender, EventArgs e) => ApplyChange(() => inventory.Add(ReadProduct()));
        private void Update_Click(object sender, EventArgs e) => ApplyChange(() => inventory.Update(ReadProduct()));
        private void Delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Delete product " + txtId.Text + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ApplyChange(() => inventory.Remove(txtId.Text));
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Product product = (Product)dgvProducts.Rows[e.RowIndex].DataBoundItem;
            txtId.Text = product.Id;
            txtId.ReadOnly = true;
            txtName.Text = product.Name;
            nudPrice.Value = product.Price;
            nudQty.Value = product.Quantity;
            var perishable = product as PerishableProduct;
            rdoPerishable.Checked = perishable != null;
            rdoGeneral.Checked = perishable == null;
            dtpExpiry.Value = perishable?.ExpiryDate ?? DateTime.Today;
            btnAdd.Enabled = false;
            btnUpdate.Enabled = btnDelete.Enabled = true;
        }

        private void Clear_Click(object sender, EventArgs e) => ClearForm();
        private void TypeChanged(object sender, EventArgs e) => dtpExpiry.Enabled = rdoPerishable.Checked;
        private void SearchChanged(object sender, EventArgs e)
        {
            RefreshView();
            ClearForm();
            txtSearch.Focus();
        }
    }
}
