using System.Collections.Generic;
using System.Data.SqlClient;
using OxtaPark.Data;
using OxtaPark.Models;

namespace OxtaPark.Services
{
    /// <summary>Queries for the Services catalogue.</summary>
    public static class ServiceService
    {
        public static List<Service> GetAll(string searchText = null)
        {
            var list = new List<Service>();
            const string sql = @"
                SELECT ServiceID, ServiceName, ServiceCode, PricePerHour
                FROM   Services
                WHERE  (@search IS NULL
                     OR ServiceName LIKE '%' + @search + '%'
                     OR ServiceCode LIKE '%' + @search + '%')
                ORDER BY ServiceName";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@search",
                        string.IsNullOrWhiteSpace(searchText)
                            ? (object)System.DBNull.Value
                            : searchText);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Service
                            {
                                ServiceID    = (int)r["ServiceID"],
                                ServiceName  = r["ServiceName"].ToString(),
                                ServiceCode  = r["ServiceCode"].ToString(),
                                PricePerHour = (decimal)r["PricePerHour"]
                            });
                }
            }
            return list;
        }
    }
}
