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
    public partial class ResetPinForm : Form
    {
        public ResetPinForm()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (txtAccountNo.Text == "" || txtNewPin.Text == "")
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

                    string query = "UPDATE Account SET Pin=@pin WHERE AccountNumber=@acc";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@pin", txtNewPin.Text);
                    cmd.Parameters.AddWithValue("@acc", txtAccountNo.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("PIN Updated Successfully");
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
