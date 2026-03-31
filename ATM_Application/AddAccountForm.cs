using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM_Application
{
    public partial class AddAccountForm : Form
    {
        public AddAccountForm()
        {
            InitializeComponent();
        }

        private void AddAccountForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtAccountNo.Text == "" || txtCardNo.Text == "" ||
                txtName.Text == "" || txtPin.Text == "" ||
                txtBalance.Text == "" || cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                string conStr = ConfigurationManager
                                .ConnectionStrings["ATMCon"]
                                .ConnectionString;

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    string query = @"INSERT INTO Account
                             (AccountNumber, CardNumber, Pin, HolderName, Balance, Status)
                             VALUES (@acc, @card, @pin, @name, @bal, @status)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@acc", txtAccountNo.Text);
                    cmd.Parameters.AddWithValue("@card", txtCardNo.Text);
                    cmd.Parameters.AddWithValue("@pin", txtPin.Text);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@bal", Convert.ToDecimal(txtBalance.Text));
                    cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Account Created Successfully");
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAccountNo.Clear();
            txtCardNo.Clear();
            txtName.Clear();
            txtPin.Clear();
            txtBalance.Clear();
            cmbStatus.SelectedIndex = -1;
        }

    }
}
