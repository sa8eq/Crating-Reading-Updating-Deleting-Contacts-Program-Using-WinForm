using ContactsBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Contacts___WinForms
{
    public partial class ContactAddEditForm : Form
    {
        public enum enMode { AddNew = 0, Update = 1}
        private enMode _Mode;
        int _ContactID;
        clsContact _Contact;
        
        public ContactAddEditForm(int ContactID)
        {
            InitializeComponent();

            _ContactID = ContactID;
            if(_ContactID==-1)
            {
                _Mode = enMode.AddNew;
            }
            else
            {
                _Mode = enMode.Update;
            }
        }

        private void _FillCountriesInComboBox(object sender, EventArgs e)
        {
            DataTable dt = clsCountry.GetAllClountries();
            foreach(DataRow row in dt.Rows)
            {
                comboBox1.Items.Add(row["CountryName"]);
            }
        }

        private void ContactAddEditForm_Load(object sender, EventArgs e)
        {
            _FillCountriesInComboBox(sender, e);
            

            if(_Mode==enMode.AddNew)
            {
                label1.Text = "Add New Contact";
                label10.Text = "???";
                _Contact = new clsContact();
                return;

            }
            _Contact = clsContact.Find(_ContactID);
            if(_Contact==null)
            {
                MessageBox.Show("This Form Will Close Becuase No _Contact With this ID Was Founr");
                this.Close();
                return;
            }
            label1.Text = "Update Contact" + _Contact.ID.ToString();
            label10.Text = _Contact.ID.ToString();
            textBox1.Text = _Contact.FirstName;
            textBox2.Text = _Contact.LastName;
            textBox3.Text = _Contact.Email;
            textBox4.Text = _Contact.Phone;
            dateTimePicker1.Value = _Contact.DateOfBirth;
            textBox5.Text = _Contact.Address;

            if(_Contact.ImagePath!="")
            {
                pictureBox1.ImageLocation = _Contact.ImagePath;
                //pictureBox1.Load(_Contact.ImagePath);
            }
            linkLabel2.Visible = (_Contact.ImagePath != "");
            comboBox1.SelectedIndex = comboBox1.FindString(clsCountry.Find(_Contact.CountryID).CountryName);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int CountryID = clsCountry.Find(comboBox1.Text).ID;
            _Contact.FirstName = textBox1.Text;
            _Contact.LastName = textBox2.Text;
            _Contact.Email = textBox3.Text;
            _Contact.Phone = textBox4.Text;
            _Contact.Address = textBox5.Text;
            _Contact.DateOfBirth = dateTimePicker1.Value;
            _Contact.CountryID = CountryID;

            if (pictureBox1.ImageLocation != null)
                _Contact.ImagePath = pictureBox1.ImageLocation;
            else
                _Contact.ImagePath = "";

            if(_Contact.Save())
            {
                MessageBox.Show("Data Saved Successfully");
            }
            else
            {
                MessageBox.Show("Failed To Save Data");
            }
            _Mode = enMode.Update;
            label1.Text = "Edit Contact ID " + _Contact.ID.ToString();
            label10.Text = _Contact.ID.ToString();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
