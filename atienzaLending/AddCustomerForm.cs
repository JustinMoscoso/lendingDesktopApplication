using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace atienzaLending
{
    public partial class AddCustomerForm : Form
    {
        public AddCustomerForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            DatabaseHelper db = new DatabaseHelper();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO Customers (FullName, Phone, Address) VALUES (@name, @phone, @address)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", textName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", textPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@address", textAddress.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Customer saved!");
            this.Close();
        }
    }
}
