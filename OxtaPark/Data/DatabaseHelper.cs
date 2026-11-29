using System.Configuration;
using System.Data.SqlClient;

namespace OxtaPark.Data
{
    /// <summary>
    /// Provides a shared SQL connection factory for the application.
    /// </summary>
    internal static class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["OxtaParkDB"].ConnectionString;
            return new SqlConnection(cs);
        }
    }
}
