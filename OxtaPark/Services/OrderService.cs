using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using OxtaPark.Data;
using OxtaPark.Models;

namespace OxtaPark.Services
{
    /// <summary>Persistence layer for Orders.</summary>
    public static class OrderService
    {
        public static int CreateOrder(Order order)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert order header
                        const string insertOrder = @"
                            INSERT INTO Orders
                                (OrderCode, CreatedDate, CreatedTime, ClientCode,
                                 Status, RentalMinutes, EmployeeID)
                            VALUES
                                (@code, @date, @time, @client,
                                 @status, @minutes, @emp);
                            SELECT SCOPE_IDENTITY();";

                        int orderId;
                        using (var cmd = new SqlCommand(insertOrder, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@code",    order.OrderCode);
                            cmd.Parameters.AddWithValue("@date",    order.CreatedDate);
                            cmd.Parameters.AddWithValue("@time",    order.CreatedTime);
                            cmd.Parameters.AddWithValue("@client",  order.ClientCode);
                            cmd.Parameters.AddWithValue("@status",  order.Status);
                            cmd.Parameters.AddWithValue("@minutes", order.RentalMinutes);
                            cmd.Parameters.AddWithValue("@emp",
                                (object)order.EmployeeID ?? DBNull.Value);
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Insert order lines
                        foreach (var svc in order.Services)
                        {
                            using (var cmd = new SqlCommand(
                                "INSERT INTO OrderServices(OrderID,ServiceID) VALUES(@oid,@sid)",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@oid", orderId);
                                cmd.Parameters.AddWithValue("@sid", svc.ServiceID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return orderId;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static List<Order> GetAll()
        {
            var list = new List<Order>();
            const string sql = @"
                SELECT o.OrderID, o.OrderCode, o.CreatedDate, o.CreatedTime,
                       o.ClientCode, c.FullName AS ClientName,
                       o.Status, o.ClosedDate, o.RentalMinutes, o.EmployeeID
                FROM   Orders  o
                JOIN   Clients c ON c.ClientCode = o.ClientCode
                ORDER BY o.CreatedDate DESC, o.CreatedTime DESC";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapHeader(r));
            }
            return list;
        }

        // ── Helpers ────────────────────────────────────────────────────
        private static Order MapHeader(SqlDataReader r) => new Order
        {
            OrderID       = (int)r["OrderID"],
            OrderCode     = r["OrderCode"].ToString(),
            CreatedDate   = (DateTime)r["CreatedDate"],
            CreatedTime   = (TimeSpan)r["CreatedTime"],
            ClientCode    = r["ClientCode"].ToString(),
            ClientName    = r["ClientName"].ToString(),
            Status        = r["Status"].ToString(),
            ClosedDate    = r["ClosedDate"] == DBNull.Value ? (DateTime?)null : (DateTime)r["ClosedDate"],
            RentalMinutes = (int)r["RentalMinutes"],
            EmployeeID    = r["EmployeeID"] == DBNull.Value ? null : r["EmployeeID"].ToString()
        };
    }
}
