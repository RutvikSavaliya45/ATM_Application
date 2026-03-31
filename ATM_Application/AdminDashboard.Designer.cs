namespace ATM_Application
{
    partial class AdminDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddAccount = new System.Windows.Forms.Button();
            this.btnViewAccounts = new System.Windows.Forms.Button();
            this.btnResetPin = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnBlockUser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(250, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "ADMIN PANEL";
            // 
            // btnAddAccount
            // 
            this.btnAddAccount.Location = new System.Drawing.Point(250, 90);
            this.btnAddAccount.Name = "btnAddAccount";
            this.btnAddAccount.Size = new System.Drawing.Size(200, 40);
            this.btnAddAccount.TabIndex = 1;
            this.btnAddAccount.Text = "Add New Account";
            this.btnAddAccount.UseVisualStyleBackColor = true;
            this.btnAddAccount.Click += new System.EventHandler(this.btnAddAccount_Click);
            // 
            // btnViewAccounts
            // 
            this.btnViewAccounts.Location = new System.Drawing.Point(250, 140);
            this.btnViewAccounts.Name = "btnViewAccounts";
            this.btnViewAccounts.Size = new System.Drawing.Size(200, 40);
            this.btnViewAccounts.TabIndex = 1;
            this.btnViewAccounts.Text = "View Accounts";
            this.btnViewAccounts.UseVisualStyleBackColor = true;
            this.btnViewAccounts.Click += new System.EventHandler(this.btnViewAccounts_Click);
            // 
            // btnResetPin
            // 
            this.btnResetPin.Location = new System.Drawing.Point(250, 190);
            this.btnResetPin.Name = "btnResetPin";
            this.btnResetPin.Size = new System.Drawing.Size(200, 40);
            this.btnResetPin.TabIndex = 1;
            this.btnResetPin.Text = "Reset PIN";
            this.btnResetPin.UseVisualStyleBackColor = true;
            this.btnResetPin.Click += new System.EventHandler(this.btnResetPin_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(250, 290);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 40);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // btnBlockUser
            // 
            this.btnBlockUser.Location = new System.Drawing.Point(250, 240);
            this.btnBlockUser.Name = "btnBlockUser";
            this.btnBlockUser.Size = new System.Drawing.Size(200, 40);
            this.btnBlockUser.TabIndex = 1;
            this.btnBlockUser.Text = "Block/Unblock User";
            this.btnBlockUser.UseVisualStyleBackColor = true;
            this.btnBlockUser.Click += new System.EventHandler(this.btnBlockUser_Click);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(682, 403);
            this.Controls.Add(this.btnBlockUser);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnResetPin);
            this.Controls.Add(this.btnViewAccounts);
            this.Controls.Add(this.btnAddAccount);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddAccount;
        private System.Windows.Forms.Button btnViewAccounts;
        private System.Windows.Forms.Button btnResetPin;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnBlockUser;
    }
}