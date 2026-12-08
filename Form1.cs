using System;
using System.Windows.Forms;
using System.Drawing;

namespace FoodMenuApp
{
    public partial class Form1 : Form
    {
        private FoodItem foodItem = new FoodItem();

        // يجهز النافذة وعناصرها المرئية.
        public Form1()
        {
            InitializeComponent();
        }

        // يلوّن الفورم ويحمّل البيانات ويفرّغ الحقول عند فتح الفورم.
        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyPastelColors();
            ReloadItems();
            ClearFields();
        }

        // يعيد تحميل أصناف الطعام من قاعدة البيانات إلى الجدول.
        private void ReloadItems()
        {
            dgvItems.DataSource = foodItem.GetAll();
            dgvItems.ClearSelection();
        }

        // يمسح حقول الإدخال ويلغي تحديد الصف الحالي.
        private void ClearFields()
        {
            txtID.Clear();
            txtName.Clear();
            cmbCategory.SelectedIndex = 0;
            numPrice.Value = 1;
            chkAvailable.Checked = true;
            dgvItems.ClearSelection();
            RefreshButtons();
        }

        // يحدد الأزرار المتاحة بحسب وجود الاسم ورقم الصنف.
        private void RefreshButtons()
        {
            bool hasName = !string.IsNullOrWhiteSpace(txtName.Text);
            bool hasId = !string.IsNullOrWhiteSpace(txtID.Text);
            btnSubmit.Enabled = hasName && !hasId;
            btnUpdate.Enabled = hasName && hasId;
            btnDelete.Enabled = hasId;
        }

        // يضيف الصنف ثم يعرض رسالة ويحدث الجدول.
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            foodItem.ItemName = txtName.Text.Trim();
            foodItem.Category = cmbCategory.Text;
            foodItem.Price = numPrice.Value;
            foodItem.IsAvailable = chkAvailable.Checked;
            foodItem.AddItem();
            MessageBox.Show("تمت إضافة الصنف بنجاح.");
            ReloadItems();
            ClearFields();
        }

        // يحدث الصنف المحدد ثم يعرض رسالة ويحدث الجدول.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            foodItem.ItemID = Convert.ToInt32(txtID.Text);
            foodItem.ItemName = txtName.Text.Trim();
            foodItem.Category = cmbCategory.Text;
            foodItem.Price = numPrice.Value;
            foodItem.IsAvailable = chkAvailable.Checked;
            foodItem.UpdateItem();
            MessageBox.Show("تم تحديث الصنف بنجاح.");
            ReloadItems();
            ClearFields();
        }

        // يحذف الصنف المحدد ثم يعرض رسالة ويحدث الجدول.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            foodItem.ItemID = Convert.ToInt32(txtID.Text);
            foodItem.DeleteItem();
            MessageBox.Show("تم حذف الصنف بنجاح.");
            ReloadItems();
            ClearFields();
        }

        // يمسح الحقول ويلغي تحديد الصف.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // ينقل بيانات الصف الذي نقر عليه المستخدم إلى الحقول.
        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow selectedRow = dgvItems.Rows[Math.Max(e.RowIndex, 0)];
            txtID.Text = selectedRow.Cells["ItemID"].Value.ToString();
            txtName.Text = selectedRow.Cells["ItemName"].Value.ToString();
            cmbCategory.Text = selectedRow.Cells["Category"].Value.ToString();
            numPrice.Value = Convert.ToDecimal(selectedRow.Cells["Price"].Value);
            chkAvailable.Checked = Convert.ToBoolean(selectedRow.Cells["IsAvailable"].Value);
            selectedRow.Selected = true;
            RefreshButtons();
        }

        // يحدث حالة الأزرار بعد تغيير الاسم.
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            RefreshButtons();
        }

        // يحدث حالة الأزرار بعد تغيير رقم الصنف.
        private void txtID_TextChanged(object sender, EventArgs e)
        {
            RefreshButtons();
        }

        // يلوّن الفورم بألوان الباستيل.
        private void ApplyPastelColors()
        {
            Color textColor = ColorTranslator.FromHtml("#4A4A5A");

            this.BackColor = ColorTranslator.FromHtml("#FFF5F7");

            btnSubmit.BackColor = ColorTranslator.FromHtml("#B8E6C9");
            btnUpdate.BackColor = ColorTranslator.FromHtml("#B5D8F7");
            btnDelete.BackColor = ColorTranslator.FromHtml("#F7B8C4");
            btnCancel.BackColor = ColorTranslator.FromHtml("#D9C8F0");

            btnSubmit.ForeColor = textColor;
            btnUpdate.ForeColor = textColor;
            btnDelete.ForeColor = textColor;
            btnCancel.ForeColor = textColor;

            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatStyle = FlatStyle.Flat;

            btnSubmit.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.BorderSize = 0;

            dgvItems.BackgroundColor = ColorTranslator.FromHtml("#FFF5F7");
            dgvItems.GridColor = ColorTranslator.FromHtml("#E8D5F2");
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#E8D5F2");
            dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = textColor;
            dgvItems.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FDF0F5");
            dgvItems.DefaultCellStyle.ForeColor = textColor;
            dgvItems.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#C9E4F5");
            dgvItems.DefaultCellStyle.SelectionForeColor = textColor;
        }
    }
}