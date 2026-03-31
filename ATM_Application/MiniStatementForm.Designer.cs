namespace ATM_Application
{
    partial class MiniStatementForm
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
            this.dgvStatement = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatement)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStatement
            // 
            this.dgvStatement.AllowUserToAddRows = false;
            this.dgvStatement.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStatement.Location = new System.Drawing.Point(0, 0);
            this.dgvStatement.Name = "dgvStatement";
            this.dgvStatement.ReadOnly = true;
            this.dgvStatement.RowHeadersWidth = 51;
            this.dgvStatement.RowTemplate.Height = 24;
            this.dgvStatement.Size = new System.Drawing.Size(563, 445);
            this.dgvStatement.TabIndex = 0;
            this.dgvStatement.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStatement_CellContentClick);
            this.dgvStatement.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvStatement_CellFormatting);
            // 
            // MiniStatementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(563, 445);
            this.Controls.Add(this.dgvStatement);
            this.Name = "MiniStatementForm";
            this.Text = "Mini Statement Form";
            this.Load += new System.EventHandler(this.MiniStatementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatement)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStatement;
    }
}