using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    // connecting to ssms
    public class Database
    {
        public static string connectionString =
            @"Server=localhost\SQLEXPRESS;Database=MealCalDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
