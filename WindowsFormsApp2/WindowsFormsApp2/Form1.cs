using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbo_category.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ClearFields()
        {
            id.Clear();
            name.Clear();
            cbo_category.SelectedIndex = -1;
            price.Clear();
            qty.Clear();
            id.Focus();
        }

        private bool CheckInput()
        {
            if (id.Text.Trim() == "" || name.Text.Trim() == "")
            {
                MessageBox.Show("ID and Name are required.");
                return false;
            }
            if (cbo_category.SelectedIndex < 0)
            {
                MessageBox.Show("Select a category.");
                return false;
            }
            decimal p;
            if (!decimal.TryParse(price.Text.Trim(), out p))
            {
                MessageBox.Show("Unit Price must be a number.");
                return false;
            }
            int q;
            if (!int.TryParse(qty.Text.Trim(), out q))
            {
                MessageBox.Show("Unit In Stock must be a whole number.");
                return false;
            }
            return true;
        }

        private bool IdExists(string newId, int skipIndex)
        {
            for (int i = 0; i < lv.Items.Count; i++)
            {
                if (i != skipIndex && lv.Items[i].Text == newId)
                {
                    return true;
                }
            }
            return false;
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            lv.SelectedItems.Clear();
            ClearFields();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!CheckInput()) return;

            if (lv.SelectedItems.Count == 0)
            {
                if (IdExists(id.Text.Trim(), -1))
                {
                    MessageBox.Show("This ID already exists.");
                    return;
                }

                ListViewItem newItem = new ListViewItem(id.Text.Trim());
                newItem.SubItems.Add(name.Text.Trim());
                newItem.SubItems.Add(cbo_category.Text);
                newItem.SubItems.Add(price.Text.Trim());
                newItem.SubItems.Add(qty.Text.Trim());
                lv.Items.Add(newItem);
            }
            else
            {
                ListViewItem item = lv.SelectedItems[0];

                if (IdExists(id.Text.Trim(), item.Index))
                {
                    MessageBox.Show("This ID already exists.");
                    return;
                }

                item.Text = id.Text.Trim();
                item.SubItems[1].Text = name.Text.Trim();
                item.SubItems[2].Text = cbo_category.Text;
                item.SubItems[3].Text = price.Text.Trim();
                item.SubItems[4].Text = qty.Text.Trim();
            }

            lv.SelectedItems.Clear();
            ClearFields();
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            DialogResult result = MessageBox.Show("Remove this product?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                lv.Items.Remove(lv.SelectedItems[0]);
                ClearFields();
            }
        }

        private void lv_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv.SelectedItems.Count == 0) return;

            ListViewItem item = lv.SelectedItems[0];
            id.Text = item.Text;
            name.Text = item.SubItems[1].Text;
            cbo_category.Text = item.SubItems[2].Text;
            price.Text = item.SubItems[3].Text;
            qty.Text = item.SubItems[4].Text;
        }
    }
}