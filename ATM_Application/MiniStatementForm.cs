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
    public partial class MiniStatementForm : Form
    {
        string accNo;

        public MiniStatementForm(string accountNumber)
        {
            InitializeComponent();
            accNo = accountNumber;
        }

        private void MiniStatementForm_Load(object sender, EventArgs e)
        {
            

            string conStr = ConfigurationManager.ConnectionStrings["ATMCon"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Id, Type, Amount, TranDate FROM Transactions WHERE AccountNumber=@acc", con);
                da.SelectCommand.Parameters.AddWithValue("@acc", accNo);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvStatement.DataSource = null;
                dgvStatement.Columns.Clear();
                dgvStatement.AutoGenerateColumns = true;
                dgvStatement.DataSource = dt;
            }
        }

        private void dgvStatement_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvStatement_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Ensure row index valid
            if (e.RowIndex < 0)
                return;

            // "Type" column value read karo
            string type =
                dgvStatement.Rows[e.RowIndex]
                .Cells["Type"]
                .Value
                .ToString();

            if (type == "Deposit")
            {
                dgvStatement.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Green;
                dgvStatement.Rows[e.RowIndex].DefaultCellStyle.Font =
                    new Font(dgvStatement.Font, FontStyle.Bold);
            }
            else if (type == "Withdraw")
            {
                dgvStatement.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
                dgvStatement.Rows[e.RowIndex].DefaultCellStyle.Font =
                    new Font(dgvStatement.Font, FontStyle.Bold);
            }
        }
    }
}
