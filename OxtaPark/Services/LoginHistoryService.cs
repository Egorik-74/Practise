using System.Collections.Generic;
using System.Data.SqlClient;
using OxtaPark.Data;
using OxtaPark.Models;

namespace OxtaPark.Services
{
    /// <summary>Queries for the login history log (admin only).</summary>
    public static class LoginHistoryService
    {
        public static List<LoginHistoryEntry> GetAll(string loginFilter = null)
        {
            var list = new List<LoginHistoryEntry>();
            const string sql = @"
                SELECT lh.LogID, lh.EmployeeID, lh.Login, lh.LoginTime, lh.LoginResult,
                       ISNULL(e.FullName, N'—') AS FullName
                FROM   LoginHistory lh
                LEFT JOIN Employees e ON e.EmployeeID = lh.EmployeeID
                WHERE  (@filter IS NULL OR lh.Login LIKE '%' + @filter + '%')
                ORDER BY lh.LoginTime DESC";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@filter",
                        string.IsNullOrWhiteSpace(loginFilter)
                            ? (object)System.DBNull.Value
                            : loginFilter);

                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new LoginHistoryEntry
                            {
                                LogID       = (int)r["LogID"],
                                EmployeeID  = r["EmployeeID"] == System.DBNull.Value
                                                ? null : r["EmployeeID"].ToString(),
                                Login       = r["Login"].ToString(),
                                LoginTime   = (System.DateTime)r["LoginTime"],
                                LoginResult = r["LoginResult"].ToString(),
                                FullName    = r["FullName"].ToString()
                            });
                }
            }
            return list;
        }
    }
}
