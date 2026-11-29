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
        /// Attempts to authenticate a user.
        /// Returns the matching <see cref="Employee"/> on success,
        /// or throws <see cref="AuthException"/> with the reason on failure.
        /// </summary>
        public static Employee Login(string login, string plainPassword)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // 1. Fetch employee by login
                const string sql = @"
                    SELECT e.EmployeeID, e.RoleID, r.RoleName, e.FullName,
                           e.Login, e.PasswordHash, e.IsBlocked, e.FailedAttempts
                    FROM   Employees e
                    JOIN   Roles     r ON r.RoleID = e.RoleID
                    WHERE  e.Login = @login";

                Employee emp = null;
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            emp = new Employee
                            {
                                EmployeeID     = reader["EmployeeID"].ToString(),
                                RoleID         = (int)reader["RoleID"],
                                RoleName       = reader["RoleName"].ToString(),
                                FullName       = reader["FullName"].ToString(),
                                Login          = reader["Login"].ToString(),
                                IsBlocked      = (bool)reader["IsBlocked"],
                                FailedAttempts = (int)reader["FailedAttempts"]
                            };
                            string storedHash = reader["PasswordHash"].ToString();
                            emp = emp.IsBlocked
                                ? throw new AuthException("Учётная запись заблокирована.")
                                : storedHash.Equals(HashPassword(plainPassword),
                                                    StringComparison.OrdinalIgnoreCase)
                                    ? emp
                                    : null;    // wrong password – handled below
                        }
                    }
                }

                // 2. Employee not found at all
                if (emp == null && !ExistsByLogin(conn, login))
                {
                    WriteHistory(conn, null, login, false);
                    throw new AuthException("Неверный логин или пароль.");
                }

                // 3. Wrong password for a known employee
                if (emp == null)
                {
                    int fails = IncrementFails(conn, login);
                    WriteHistory(conn, GetEmployeeIDByLogin(conn, login), login, false);
                    if (fails >= MaxFailedAttempts)
                    {
                        BlockAccount(conn, login);
                        throw new AuthException(
                            $"Превышено число попыток ({MaxFailedAttempts}). Учётная запись заблокирована.");
                    }
                    throw new AuthException(
                        $"Неверный пароль. Осталось попыток: {MaxFailedAttempts - fails}.");
                }

                // 4. Success – reset failed counter, write history
                ResetFails(conn, emp.EmployeeID);
                WriteHistory(conn, emp.EmployeeID, login, true);
                return emp;
            }
        }

        // ── Helpers ────────────────────────────────────────────────────
        private static bool ExistsByLogin(SqlConnection conn, string login)
        {
            using (var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Employees WHERE Login=@l", conn))
            {
                cmd.Parameters.AddWithValue("@l", login);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private static string GetEmployeeIDByLogin(SqlConnection conn, string login)
        {
            using (var cmd = new SqlCommand(
                "SELECT EmployeeID FROM Employees WHERE Login=@l", conn))
            {
                cmd.Parameters.AddWithValue("@l", login);
                return cmd.ExecuteScalar()?.ToString();
            }
        }

        private static int IncrementFails(SqlConnection conn, string login)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Employees SET FailedAttempts=FailedAttempts+1 WHERE Login=@l;" +
                "SELECT FailedAttempts FROM Employees WHERE Login=@l", conn))
            {
                cmd.Parameters.AddWithValue("@l", login);
                return (int)cmd.ExecuteScalar();
            }
        }

        private static void BlockAccount(SqlConnection conn, string login)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Employees SET IsBlocked=1 WHERE Login=@l", conn))
            {
                cmd.Parameters.AddWithValue("@l", login);
                cmd.ExecuteNonQuery();
            }
        }

        private static void ResetFails(SqlConnection conn, string employeeID)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Employees SET FailedAttempts=0 WHERE EmployeeID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", employeeID);
                cmd.ExecuteNonQuery();
            }
        }

        private static void WriteHistory(SqlConnection conn,
                                         string employeeID, string login, bool success)
        {
            const string sql = @"
                INSERT INTO LoginHistory(EmployeeID, Login, LoginTime, LoginResult)
                VALUES(@empID, @login, GETDATE(), @result)";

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
