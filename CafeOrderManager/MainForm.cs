using System;
using System.Linq;
using System.Windows.Forms;

namespace CafeOrderManager
{
    public partial class MainForm : Form
    {
        private readonly OrderManager orderManager = new OrderManager();

        public MainForm()
        {
            InitializeComponent();
            numQuantity.Value = 1;
            UpdateStats();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var name = txtItemName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter item name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var quantity = (int)numQuantity.Value;
            var price = numUnitPrice.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be at least 1.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Price must be greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = orderManager.GetNextId();
            var order = new Order(id, name, quantity, price, DateTime.Now);
            orderManager.Add(order);

            RefreshOrderList();
            UpdateStats();
            ClearInputs();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstOrders.SelectedItem is Order order)
            {
                orderManager.RemoveById(order.Id);
                RefreshOrderList();
                UpdateStats();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text files|*.txt|All files|*.*";
                dialog.FileName = "orders.txt";

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    orderManager.SaveToFile(dialog.FileName);
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Text files|*.txt|All files|*.*";

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    orderManager.LoadFromFile(dialog.FileName);
                    RefreshOrderList();
                    UpdateStats();
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshOrderList();
        }

        private void RefreshOrderList()
        {
            var filtered = orderManager.Search(txtSearch.Text).ToList();

            lstOrders.BeginUpdate();
            lstOrders.Items.Clear();
            foreach (var order in filtered)
                lstOrders.Items.Add(order);
            lstOrders.EndUpdate();
        }

        private void UpdateStats()
        {
            lblTotalOrders.Text = "Total orders: " + orderManager.Orders.Count;
            lblTotalRevenue.Text = "Total revenue: " + orderManager.GetTotalRevenue().ToString("C2");
        }

        private void ClearInputs()
        {
            txtItemName.Clear();
            numQuantity.Value = 1;
            numUnitPrice.Value = 0;
            txtItemName.Focus();
        }
    }
}
