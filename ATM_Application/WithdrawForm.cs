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
    public partial class WithdrawForm : Form
    {
        string accNo;

        public WithdrawForm(string accountNumber)
        {
            InitializeComponent();
            accNo = accountNumber;
        }

        private void WithdrawForm_Load(object sender, EventArgs e)
        {
            
        }
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (txtAmount.Text == "")
            {
                MessageBox.Show("Enter amount");
                return;
            }

            decimal amt = Convert.ToDecimal(txtAmount.Text);
            string conStr = ConfigurationManager.ConnectionStrings["ATMCon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // 1️⃣ Get Balance
                SqlCommand balCmd = new SqlCommand(
                    "SELECT Balance FROM Account WHERE AccountNumber=@acc", con);
                balCmd.Parameters.AddWithValue("@acc", accNo);

                decimal balance = Convert.ToDecimal(balCmd.ExecuteScalar());

                if (amt <= 0)
                {
                    MessageBox.Show("Invalid amount");
                    return;
                }

                if (amt > balance)
                {
                    MessageBox.Show("Insufficient Balance");
                    return;
                }

                // 2️⃣ Update Balance
                SqlCommand wdCmd = new SqlCommand(
                    "UPDATE Account SET Balance = Balance - @amt WHERE AccountNumber=@acc", con);
                wdCmd.Parameters.AddWithValue("@amt", amt);
                wdCmd.Parameters.AddWithValue("@acc", accNo);
                wdCmd.ExecuteNonQuery();

                // 3️⃣ Insert Transaction
                SqlCommand trCmd = new SqlCommand(
                    @"INSERT INTO Transactions 
              (AccountNumber, Type, Amount, TranDate)
              VALUES (@acc, 'Withdraw', @amt, GETDATE())", con);
                trCmd.Parameters.AddWithValue("@acc", accNo);
                trCmd.Parameters.AddWithValue("@amt", amt);
                trCmd.ExecuteNonQuery();

                MessageBox.Show("Withdraw Successful");
                this.Close();
            }
        }

    }
}
