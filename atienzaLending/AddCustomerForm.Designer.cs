namespace atienzaLending
{
    partial class AddCustomerForm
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

            this.txtName = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.Label();

            this.textName = new System.Windows.Forms.TextBox();
            this.textPhone = new System.Windows.Forms.TextBox();
            this.textAddress = new System.Windows.Forms.TextBox();

            this.btnSave = new System.Windows.Forms.Button();

            this.panel.SuspendLayout();
            this.SuspendLayout();

            // ================= PANEL =================
            this.panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel.BackColor = System.Drawing.Color.White;

            // ================= TITLE =================
            this.lblTitle.Text = "Add Customer";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.AutoSize = true;

            // ================= LABELS =================
            this.txtName.Text = "Full Name";
            this.txtName.Location = new System.Drawing.Point(20, 70);

            this.txtPhone.Text = "Phone";
            this.txtPhone.Location = new System.Drawing.Point(20, 120);

            this.txtAddress.Text = "Address";
            this.txtAddress.Location = new System.Drawing.Point(20, 170);

            // ================= TEXTBOXES =================
            this.textName.Location = new System.Drawing.Point(20, 90);
            this.textName.Width = 250;

            this.textPhone.Location = new System.Drawing.Point(20, 140);
            this.textPhone.Width = 250;

            this.textAddress.Location = new System.Drawing.Point(20, 190);
            this.textAddress.Width = 250;

            // ================= BUTTON =================
            this.btnSave.Text = "Save Customer";
            this.btnSave.Location = new System.Drawing.Point(20, 240);
            this.btnSave.Width = 250;
            this.btnSave.Height = 40;
            this.btnSave.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // ================= ADD CONTROLS =================
            this.panel.Controls.Add(this.lblTitle);
            this.panel.Controls.Add(this.txtName);
            this.panel.Controls.Add(this.txtPhone);
            this.panel.Controls.Add(this.txtAddress);
            this.panel.Controls.Add(this.textName);
            this.panel.Controls.Add(this.textPhone);
            this.panel.Controls.Add(this.textAddress);
            this.panel.Controls.Add(this.btnSave);

            // ================= FORM =================
            this.ClientSize = new System.Drawing.Size(300, 320);
            this.Controls.Add(this.panel);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Customer";
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label txtName;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.TextBox textPhone;
        private System.Windows.Forms.Label txtPhone;
        private System.Windows.Forms.TextBox textAddress;
        private System.Windows.Forms.Label txtAddress;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Label lblTitle;
    }
}