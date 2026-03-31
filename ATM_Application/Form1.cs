using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;


namespace ATM_Application
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please select role");
                return;
            }

            string role = cmbRole.SelectedItem.ToString();
            string id = txtId.Text.Trim();
            string pin = txtPin.Text.Trim();

            if (id == "" || pin == "")
            {
                MessageBox.Show("Please enter all details");
                return;
            }

            string conStr = ConfigurationManager.ConnectionStrings["ATMCon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                if (role == "Admin")
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Admin WHERE Username=@id AND Password=@pin", con);

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@pin", pin);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count == 1)
                    {
                        MessageBox.Show("Admin Login Successful");
                        AdminDashboard admin = new AdminDashboard();
                        admin.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Admin Credentials");
                    }
                }
                else // USER
                {
                    SqlCommand cmd = new SqlCommand(
                        @"SELECT AccountNumber 
                        FROM Account 
                        WHERE CardNumber=@id 
                        AND Pin=@pin 
                        AND Status='Active'", con);

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@pin", pin);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string accNo = result.ToString();

                        MessageBox.Show("User Login Successful");

                        UserDashboard user = new UserDashboard(accNo);
                        user.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Card Number or PIN");
                    }
                }

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtPin.Clear();
            cmbRole.SelectedIndex = -1;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbRole.SelectedItem == null)
                return;

            string role = cmbRole.SelectedItem.ToString();

            if (role == "User")
            {
                // Only numbers allowed
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            else if (role == "Admin")
            {
                // Allow letters + numbers + control keys
                if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }kari
        }
    }
}
