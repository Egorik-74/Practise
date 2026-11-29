using System.Collections.Generic;
using System.Data.SqlClient;
using OxtaPark.Data;
using OxtaPark.Models;

namespace OxtaPark.Services
{
    /// <summary>CRUD operations for Clients.</summary>
    public static class ClientService
    {
        public static List<Client> GetAll(string searchText = null)
        {
            var list = new List<Client>();
            const string baseSql = @"
                SELECT ClientCode, FullName, PassportData, BirthDate, Address, Email, Phone
                FROM   Clients
                WHERE  (@search IS NULL
                     OR FullName    LIKE '%' + @search + '%'
                     OR ClientCode  LIKE '%' + @search + '%'
                     OR Email       LIKE '%' + @search + '%')
                ORDER BY FullName";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(baseSql, conn))
                {
                    cmd.Parameters.AddWithValue("@search",
                        string.IsNullOrWhiteSpace(searchText) ? (object)System.DBNull.Value : searchText);

                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(Map(r));
                }
            }
            return list;
        }

        public static Client GetByCode(string code)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT ClientCode,FullName,PassportData,BirthDate,Address,Email,Phone " +
                    "FROM Clients WHERE ClientCode=@c", conn))
                {
                    cmd.Parameters.AddWithValue("@c", code);
                    using (var r = cmd.ExecuteReader())
                        return r.Read() ? Map(r) : null;
                }
            }
        }

        public static void Add(Client c)
        {
            const string sql = @"
                INSERT INTO Clients(ClientCode,FullName,PassportData,BirthDate,Address,Email,Phone)
                VALUES(@code,@name,@pass,@bd,@addr,@email,@phone)";
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    AddParams(cmd, c);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Helpers ────────────────────────────────────────────────────
        private static Client Map(SqlDataReader r) => new Client
        {
            ClientCode   = r["ClientCode"].ToString(),
            FullName     = r["FullName"].ToString(),
            PassportData = r["PassportData"].ToString(),
            BirthDate    = (System.DateTime)r["BirthDate"],
            Address      = r["Address"].ToString(),
            Email        = r["Email"].ToString(),
            Phone        = r["Phone"] == System.DBNull.Value ? null : r["Phone"].ToString()
        };

        private static void AddParams(SqlCommand cmd, Client c)
        {
            cmd.Parameters.AddWithValue("@code",  c.ClientCode);
            cmd.Parameters.AddWithValue("@name",  c.FullName);
            cmd.Parameters.AddWithValue("@pass",  c.PassportData);
            cmd.Parameters.AddWithValue("@bd",    c.BirthDate);
            cmd.Parameters.AddWithValue("@addr",  c.Address);
            cmd.Parameters.AddWithValue("@email", c.Email);
            cmd.Parameters.AddWithValue("@phone",
                string.IsNullOrEmpty(c.Phone) ? (object)System.DBNull.Value : c.Phone);
        }
    }
}
