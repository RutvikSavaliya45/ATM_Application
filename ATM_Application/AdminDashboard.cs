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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }
        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            AddAccountForm frm = new AddAccountForm();
            frm.ShowDialog();
        }

        private void btnViewAccounts_Click(object sender, EventArgs e)
        {
            ViewAccountsForm frm = new ViewAccountsForm();
            frm.ShowDialog();
        }

        private void btnResetPin_Click(object sender, EventArgs e)
        {
            ResetPinForm frm = new ResetPinForm();
            frm.ShowDialog();
        }

        private void btnBlockUser_Click(object sender, EventArgs e)
        {
            AccountStatusForm frm = new AccountStatusForm();
            frm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm();
            lf.Show();
            this.Close();
        }
    }
}
