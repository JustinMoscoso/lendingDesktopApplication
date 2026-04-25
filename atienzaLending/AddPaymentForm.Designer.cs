namespace atienzaLending
{
    partial class AddPaymentForm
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
            this.panel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();

            this.cmbLoan = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();

            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();

            this.btnSave = new System.Windows.Forms.Button();

            this.panel.SuspendLayout();
            this.SuspendLayout();

            // ================= PANEL =================
            this.panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel.BackColor = System.Drawing.Color.White;

            // ================= TITLE =================
            this.lblTitle.Text = "Add Payment";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.AutoSize = true;

            // ================= LOAN =================
            this.label1.Text = "Select Loan";
            this.label1.Location = new System.Drawing.Point(20, 70);

            this.cmbLoan.Location = new System.Drawing.Point(20, 90);
            this.cmbLoan.Width = 250;

            // ================= AMOUNT =================
            this.label2.Text = "Payment Amount";
            this.label2.Location = new System.Drawing.Point(20, 130);

            this.txtAmount.Location = new System.Drawing.Point(20, 150);
            this.txtAmount.Width = 250;

            // ================= BUTTON =================
            this.btnSave.Text = "Save Payment";
            this.btnSave.Location = new System.Drawing.Point(20, 200);
            this.btnSave.Width = 250;
            this.btnSave.Height = 40;
            this.btnSave.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // ================= ADD CONTROLS =================
            this.panel.Controls.Add(this.lblTitle);
            this.panel.Controls.Add(this.label1);
            this.panel.Controls.Add(this.cmbLoan);
            this.panel.Controls.Add(this.label2);
            this.panel.Controls.Add(this.txtAmount);
            this.panel.Controls.Add(this.btnSave);

            // ================= FORM =================
            this.ClientSize = new System.Drawing.Size(300, 270);
            this.Controls.Add(this.panel);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Payment";
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.Load += new System.EventHandler(this.AddPaymentForm_Load);

            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ComboBox cmbLoan;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Label lblTitle;
    }
}