using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace atienzaLending
{
    public class DatabaseHelper
    {
        private string connectionString =
            @"Server=LAPTOP-B0B7K4AB\SQLEXPRESS;Database=atienzalending;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }

}
