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
    public partial class AddLoanForm : Form
    {
        public AddLoanForm()
        {
            InitializeComponent();
        }

        private void AddLoanForm_Load(object sender, EventArgs e)
        {
            DatabaseHelper db = new DatabaseHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT CustomerID, FullName FROM Customers", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "CustomerID";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DatabaseHelper db = new DatabaseHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO Loans 
            (CustomerID, LoanDate, DueDate, Amount, Notes) 
            VALUES (@cid, GETDATE(), @due, @amount, @notes)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@cid", cmbCustomer.SelectedValue);
                cmd.Parameters.AddWithValue("@due", dtpDueDate.Value);
                cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(txtAmount.Text));
                cmd.Parameters.AddWithValue("@notes", txtNotes.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Loan added!");
            this.Close();
        }
    }
}
