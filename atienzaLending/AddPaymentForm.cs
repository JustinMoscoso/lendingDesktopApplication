using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace atienzaLending
{
    public partial class AddPaymentForm : Form
    {
        public AddPaymentForm()
        {
            InitializeComponent();
        }

        private void AddPaymentForm_Load(object sender, EventArgs e)
        {
            DatabaseHelper db = new DatabaseHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
        SELECT LoanID, 
               CAST(LoanID AS VARCHAR) + ' - ' + 
               CAST(Amount AS VARCHAR) AS DisplayText
        FROM Loans";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbLoan.DataSource = dt;
                cmbLoan.DisplayMember = "DisplayText";
                cmbLoan.ValueMember = "LoanID";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DatabaseHelper db = new DatabaseHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO Payments (LoanID, PaymentDate, Amount) VALUES (@loan, GETDATE(), @amount)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@loan", cmbLoan.SelectedValue);
                cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(txtAmount.Text));

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Payment added!");
            this.Close();
        }
    }
}
