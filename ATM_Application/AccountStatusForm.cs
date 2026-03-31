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
    public partial class AccountStatusForm : Form
    {
        public AccountStatusForm()
        {
            InitializeComponent();
        }

        private void btnBlock_Click(object sender, EventArgs e)
        {
            UpdateStatus("Blocked");
        }

        private void btnUnblock_Click(object sender, EventArgs e)
        {
            UpdateStatus("Active");
        }
        private void UpdateStatus(string status)
        {
            if (txtAccountNo.Text == "")
            {
                MessageBox.Show("Enter Account Number");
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

                    string query = "UPDATE Account SET Status=@status WHERE AccountNumber=@acc";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@acc", txtAccountNo.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Account " + status + " Successfully");
                    else
                        MessageBox.Show("Account Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
