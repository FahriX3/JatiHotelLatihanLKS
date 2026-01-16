using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace JatiHotel
{
    internal class Koneksi
    {
        public static string conectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=JatiHotel;Integrated Security=True;TrustServerCertificate=True"; 
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(conectionString);
        }
    }
}
