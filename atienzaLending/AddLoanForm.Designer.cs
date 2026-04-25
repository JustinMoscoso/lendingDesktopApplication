namespace atienzaLending
{
    partial class AddLoanForm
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

            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();

            this.label1 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();

            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();

            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();

            this.btnSave = new System.Windows.Forms.Button();

            this.panel.SuspendLayout();
            this.SuspendLayout();

            // ================= PANEL =================
            this.panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel.BackColor = System.Drawing.Color.White;

            // ================= TITLE =================
            this.lblTitle.Text = "Add Loan";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.AutoSize = true;

            // ================= CUSTOMER =================
            this.lblCustomer.Text = "Customer";
            this.lblCustomer.Location = new System.Drawing.Point(20, 70);

            this.cmbCustomer.Location = new System.Drawing.Point(20, 90);
            this.cmbCustomer.Width = 250;

            // ================= AMOUNT =================
            this.label1.Text = "Loan Amount";
            this.label1.Location = new System.Drawing.Point(20, 130);

            this.txtAmount.Location = new System.Drawing.Point(20, 150);
            this.txtAmount.Width = 250;

            // ================= DATE =================
            this.lblDate.Text = "Due Date";
            this.lblDate.Location = new System.Drawing.Point(20, 190);

            this.dtpDueDate.Location = new System.Drawing.Point(20, 210);
            this.dtpDueDate.Width = 250;

            // ================= NOTES =================
            this.lblNotes.Text = "Notes";
            this.lblNotes.Location = new System.Drawing.Point(20, 250);

            this.txtNotes.Location = new System.Drawing.Point(20, 270);
            this.txtNotes.Width = 250;

            // ================= BUTTON =================
            this.btnSave.Text = "Save Loan";
            this.btnSave.Location = new System.Drawing.Point(20, 320);
            this.btnSave.Width = 250;
            this.btnSave.Height = 40;
            this.btnSave.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // ================= ADD CONTROLS =================
            this.panel.Controls.Add(this.lblTitle);
            this.panel.Controls.Add(this.lblCustomer);
            this.panel.Controls.Add(this.cmbCustomer);
            this.panel.Controls.Add(this.label1);
            this.panel.Controls.Add(this.txtAmount);
            this.panel.Controls.Add(this.lblDate);
            this.panel.Controls.Add(this.dtpDueDate);
            this.panel.Controls.Add(this.lblNotes);
            this.panel.Controls.Add(this.txtNotes);
            this.panel.Controls.Add(this.btnSave);

            // ================= FORM =================
            this.ClientSize = new System.Drawing.Size(300, 400);
            this.Controls.Add(this.panel);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Loan";
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.Load += new System.EventHandler(this.AddLoanForm_Load);

            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Label lblTitle;
    }
}