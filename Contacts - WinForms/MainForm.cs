using ContactsBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contacts___WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }
        private void _RefreshContactsList()
        {
            // ربط الجريد بجدول البيانات القادم من الكلاس
            dgvAllContacts.DataSource = clsContact.GetAllContacts();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ContactAddEditForm frm = new ContactAddEditForm((int)dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            // 1. نقوم بتحديد الزرار التي ستظهر في الرسالة (YesNo)
            // 2. نقوم بمقارنة النتيجة بـ DialogResult.Yes
            if (MessageBox.Show("Are you sure you want delete this contact [" + dgvAllContacts.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (clsContact.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact Deleted Successfuly");
                }
                else
                {
                    MessageBox.Show("Deleting contact Failed");
                }
            }
            _RefreshContactsList();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ContactAddEditForm frm = new ContactAddEditForm(-1);
            frm.ShowDialog();
            _RefreshContactsList();
        }
    }
}
