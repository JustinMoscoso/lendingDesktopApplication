using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace atienzaLending
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            new AddCustomerForm().ShowDialog();
        }

        private void btnAddLoan_Click(object sender, EventArgs e)
        {
            new AddLoanForm().ShowDialog();
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            new AddPaymentForm().ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
            ColorRows();
        }
        void ColorRows()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();

                if (status == "Paid")
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (status == "Overdue")
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                else
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
            }
        }
        void LoadData()
        {
            DatabaseHelper db = new DatabaseHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
        SELECT 
            L.LoanID,
            C.FullName,
            L.Amount AS TotalLoan,
            L.Penalty,
            ISNULL(SUM(P.Amount), 0) AS TotalPaid,
            (L.Amount + L.Penalty) - ISNULL(SUM(P.Amount), 0) AS Balance,
            L.DueDate,
            CASE 
                WHEN (L.Amount + L.Penalty) - ISNULL(SUM(P.Amount), 0) <= 0 THEN 'Paid'
                WHEN GETDATE() > L.DueDate THEN 'Overdue'
                ELSE 'Pending'
            END AS Status
        FROM Loans L
        JOIN Customers C ON L.CustomerID = C.CustomerID
        LEFT JOIN Payments P ON L.LoanID = P.LoanID
        GROUP BY L.LoanID, C.FullName, L.Amount, L.Penalty, L.DueDate";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }

            ColorRows(); // apply colors
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
