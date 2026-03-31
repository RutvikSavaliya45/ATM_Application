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
    public partial class DepositForm : Form
    {
        string accNo;

        public DepositForm(string accountNumber)
        {
            InitializeComponent();
            accNo = accountNumber;
        }

        private void DepositForm_Load(object sender, EventArgs e)
        {

        }
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (txtAmount.Text == "")
            {
                MessageBox.Show("Enter amount");
                return;
            }

            decimal amt = Convert.ToDecimal(txtAmount.Text);
            if (amt <= 0)
            {
                MessageBox.Show("Invalid amount");
                return;
            }

            string conStr = ConfigurationManager.ConnectionStrings["ATMCon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // 1️⃣ Update Balance
                SqlCommand dpCmd = new SqlCommand(
                    "UPDATE Account SET Balance = Balance + @amt WHERE AccountNumber=@acc", con);
                dpCmd.Parameters.AddWithValue("@amt", amt);
                dpCmd.Parameters.AddWithValue("@acc", accNo);
                dpCmd.ExecuteNonQuery();

                // 2️⃣ Insert Transaction
                SqlCommand trCmd = new SqlCommand(
                    @"INSERT INTO Transactions 
              (AccountNumber, Type, Amount, TranDate)
              VALUES (@acc, 'Deposit', @amt, GETDATE())", con);
                trCmd.Parameters.AddWithValue("@acc", accNo);
                trCmd.Parameters.AddWithValue("@amt", amt);
                trCmd.ExecuteNonQuery();

                MessageBox.Show("Deposit Successful");
                this.Close();
            }
        }

    }
}
