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
    public partial class BalanceForm : Form
    {
        string accNo;

        public BalanceForm(string accountNo)
        {
            InitializeComponent();
            accNo = accountNo;
        }

        private void BalanceForm_Load(object sender, EventArgs e)
        {
            string conStr = ConfigurationManager.ConnectionStrings["ATMCon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Balance FROM Account WHERE AccountNumber=@acc", con);
                cmd.Parameters.AddWithValue("@acc", accNo);

                lblBalance.Text = "Your Balance: ₹ " + cmd.ExecuteScalar().ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
