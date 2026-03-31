using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM_Application
{
    public partial class UserDashboard : Form
    {
        public string AccountNumber;

        public UserDashboard(string accNo)
        {
            InitializeComponent();
            AccountNumber = accNo;
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome Account : " + AccountNumber;
        }

        private void btnBalance_Click(object sender, EventArgs e)
        {
            BalanceForm bf = new BalanceForm(AccountNumber);
            bf.ShowDialog();
        }
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            WithdrawForm wf = new WithdrawForm(AccountNumber);
            wf.ShowDialog();
        }
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            DepositForm df = new DepositForm(AccountNumber);
            df.ShowDialog();
        }
        private void btnStatement_Click(object sender, EventArgs e)
        {
            MiniStatementForm ms = new MiniStatementForm(AccountNumber);
            ms.ShowDialog();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm();
            lf.Show();
            this.Close();
        }

    }

}
