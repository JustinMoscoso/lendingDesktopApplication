namespace atienzaLending
{
    partial class Form1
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnAddCustomer = new System.Windows.Forms.Button();
            this.btnAddLoan = new System.Windows.Forms.Button();
            this.btnAddPayment = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.search = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();

            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // ================= PANEL TOP =================
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 130;
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.search);
            this.panelTop.Controls.Add(this.txtSearch);
            this.panelTop.Controls.Add(this.lblTotal);
            this.panelTop.Controls.Add(this.btnAddCustomer);
            this.panelTop.Controls.Add(this.btnAddLoan);
            this.panelTop.Controls.Add(this.btnAddPayment);
            this.panelTop.Controls.Add(this.btnRefresh);

            // ================= TITLE =================
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Lending System - Sari Sari Store";
            this.lblTitle.Location = new System.Drawing.Point(20, 10);

            // ================= SEARCH =================
            this.search.Text = "Search:";
            this.search.Location = new System.Drawing.Point(20, 55);
            this.search.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.txtSearch.Location = new System.Drawing.Point(90, 52);
            this.txtSearch.Width = 200;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);

            // ================= TOTAL =================
            this.lblTotal.Text = "Total: ₱0";
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(600, 15);
            this.lblTotal.AutoSize = true;

            // ================= BUTTON STYLE FUNCTION =================
            void StyleButton(System.Windows.Forms.Button btn, int x)
            {
                btn.Width = 130;
                btn.Height = 40;
                btn.Location = new System.Drawing.Point(x, 80);
                btn.BackColor = System.Drawing.Color.DodgerBlue;
                btn.ForeColor = System.Drawing.Color.White;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            }

            // ================= BUTTONS =================
            this.btnAddCustomer.Text = "Add Customer";
            StyleButton(this.btnAddCustomer, 20);
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);

            this.btnAddLoan.Text = "Add Loan";
            StyleButton(this.btnAddLoan, 160);
            this.btnAddLoan.Click += new System.EventHandler(this.btnAddLoan_Click);

            this.btnAddPayment.Text = "Add Payment";
            StyleButton(this.btnAddPayment, 300);
            this.btnAddPayment.Click += new System.EventHandler(this.btnAddPayment_Click);

            this.btnRefresh.Text = "Refresh";
            StyleButton(this.btnRefresh, 440);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // ================= DATAGRID =================
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.EnableHeadersVisualStyles = false;

            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.DodgerBlue;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.WhiteSmoke;

            // ================= FORM =================
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelTop);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lending System";
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.Load += new System.EventHandler(this.Form1_Load);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAddCustomer;
        private System.Windows.Forms.Button btnAddLoan;
        private System.Windows.Forms.Button btnAddPayment;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label search;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dataGridView1;

        // ✅ ADD THESE
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTotal;
    }
}

