using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contacts_DAL
{
    static class clsDataAccessSettings
    {
        public static string ConnectionString = "Server=.;Database=ContactsDB;User Id=sa;Password=123456;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
