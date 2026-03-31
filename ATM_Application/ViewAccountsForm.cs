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
    public partial class ViewAccountsForm : Form
    {
        public ViewAccountsForm()
        {
            InitializeComponent();
        }

        private void ViewAccountsForm_Load(object sender, EventArgs e)
        {
            LoadAccounts();
        }
        private void LoadAccounts()
        {
            try
            {
                string conStr = ConfigurationManager
                                .ConnectionStrings["ATMCon"]
                                .ConnectionString;

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    string query = "SELECT AccountNumber, CardNumber, Pin, HolderName, Balance, Status FROM Account";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAccounts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAccounts();
        }
    }
}
