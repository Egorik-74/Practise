using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using OxtaPark.Data;
using OxtaPark.Models;

namespace OxtaPark.Services
{
    /// <summary>
    /// Handles employee authentication, password hashing,
    /// failed-attempt tracking and account blocking.
    /// </summary>
    public static class AuthService
    {
        private const int MaxFailedAttempts = 3;

        // ── Password hashing ────────────────────────────────────────────
        public static string HashPassword(string plainText)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        // ── Core login logic ────────────────────────────────────────────
        /// <summary>
        /// Attempts to authenticate an employee.
        /// Returns the matching <see cref="Employee"/> on success,
        /// or throws <see cref="AuthException"/> with the reason on failure.
        /// </summary>
        public static Employee Login(string login, string plainPassword)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                const string sql = @"
                    SELECT e.EmployeeID, e.RoleID, r.RoleName, e.FullName,
                           e.Login, e.PasswordHash, e.IsBlocked, e.FailedAttempts
                    FROM   Employees e
                    JOIN   Roles     r ON r.RoleID = e.RoleID
                    WHERE  e.Login = @login";

                Employee emp        = null;
                string  storedHash  = null;
                bool    isBlocked   = false;

                // 1. Look up the employee record
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isBlocked  = (bool)reader["IsBlocked"];
                            storedHash = reader["PasswordHash"].ToString();
                            emp = new Employee
                            {
                                EmployeeID     = reader["EmployeeID"].ToString(),
                                RoleID         = (int)reader["RoleID"],
                                RoleName       = reader["RoleName"].ToString(),
                                FullName       = reader["FullName"].ToString(),
                                Login          = reader["Login"].ToString(),
                                IsBlocked      = isBlocked,
                                FailedAttempts = (int)reader["FailedAttempts"]
                            };
                        }
                    }
                }

                // 2. Unknown login
                if (emp == null)
                {
                    WriteHistory(conn, null, login, false);
                    throw new AuthException("Неверный логин или пароль.");
                }

                // 3. Account blocked
                if (isBlocked)
                {
                    WriteHistory(conn, emp.EmployeeID, login, false);
                    throw new AuthException("Учётная запись заблокирована.");
                }

                // 4. Wrong password
                if (!storedHash.Equals(HashPassword(plainPassword),
                        StringComparison.OrdinalIgnoreCase))
                {
                    int fails = IncrementFails(conn, emp.EmployeeID);
                    WriteHistory(conn, emp.EmployeeID, login, false);

                    if (fails >= MaxFailedAttempts)
                    {
                        BlockAccount(conn, emp.EmployeeID);
                        throw new AuthException(
                            $"Превышено число попыток ({MaxFailedAttempts}). " +
                            "Учётная запись заблокирована.");
                    }

                    throw new AuthException(
                        $"Неверный пароль. Осталось попыток: {MaxFailedAttempts - fails}.");
                }

                // 5. Success
                ResetFails(conn, emp.EmployeeID);
                WriteHistory(conn, emp.EmployeeID, login, true);
                return emp;
            }
        }

        // ── Helpers ─────────────────────────────────────────────────────
        private static int IncrementFails(SqlConnection conn, string employeeID)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Employees SET FailedAttempts = FailedAttempts + 1 " +
                "WHERE EmployeeID = @id; " +
                "SELECT FailedAttempts FROM Employees WHERE EmployeeID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", employeeID);
                return (int)cmd.ExecuteScalar();
            }
        }

        private static void BlockAccount(SqlConnection conn, string employeeID)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Employees SET IsBlocked = 1 WHERE EmployeeID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", employeeID);
                cmd.ExecuteNonQuery();
            }
        }

        private static void ResetFails(SqlConnection conn, string employeeID)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Employees SET FailedAttempts = 0 WHERE EmployeeID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", employeeID);
                cmd.ExecuteNonQuery();
            }
        }

        private static void WriteHistory(SqlConnection conn,
                                         string employeeID, string login, bool success)
        {
            const string sql = @"
                INSERT INTO LoginHistory (EmployeeID, Login, LoginTime, LoginResult)
                VALUES (@empID, @login, GETDATE(), @result)";

            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@empID",
                    (object)employeeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@login",  login);
                cmd.Parameters.AddWithValue("@result", success ? "Успешно" : "Неуспешно");
                cmd.ExecuteNonQuery();
            }
        }
    }

    /// <summary>Thrown when authentication fails for any reason.</summary>
    public class AuthException : Exception
    {
        public AuthException(string message) : base(message) { }
    }
}
