using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Threading;
using OxtaPark.Data;
using OxtaPark.Models;
using OxtaPark.Services;

namespace OxtaPark.Views
{
    /// <summary>
    /// Administrator window – login history with filter + employee management.
    /// Only reachable by RoleID = 3 (Администратор).
    /// </summary>
    public partial class AdminWindow : Window
    {
        private readonly Employee        _currentUser;
        private readonly DispatcherTimer _timer     = new DispatcherTimer();
        private readonly DateTime        _loginTime = DateTime.Now;

        public AdminWindow(Employee employee)
        {
            InitializeComponent();
            _currentUser = employee;
            TxtRole.Text = $"{employee.FullName}  |  {employee.RoleName}";
            LoadHistory();
            LoadEmployees();
            StartTimer();
        }

        // ── Login history ────────────────────────────────────────────────
        private void LoadHistory(string filter = null)
        {
            try
            {
                DgHistory.ItemsSource = LoginHistoryService.GetAll(filter);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
            => LoadHistory(TxtFilter.Text.Trim());

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtFilter.Clear();
            LoadHistory();
        }

        // ── Employees ────────────────────────────────────────────────────
        private void LoadEmployees()
        {
            try
            {
                DgEmployees.ItemsSource = GetAllEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private System.Collections.Generic.List<Employee> GetAllEmployees()
        {
            var list = new System.Collections.Generic.List<Employee>();
            const string sql = @"
                SELECT e.EmployeeID, e.RoleID, r.RoleName, e.FullName,
                       e.Login, e.IsBlocked, e.FailedAttempts
                FROM   Employees e
                JOIN   Roles r ON r.RoleID = e.RoleID
                ORDER BY e.FullName";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Employee
                        {
                            EmployeeID     = r["EmployeeID"].ToString(),
                            RoleID         = (int)r["RoleID"],
                            RoleName       = r["RoleName"].ToString(),
                            FullName       = r["FullName"].ToString(),
                            Login          = r["Login"].ToString(),
                            IsBlocked      = (bool)r["IsBlocked"],
                            FailedAttempts = (int)r["FailedAttempts"]
                        });
            }
            return list;
        }

        private void BtnUnblock_Click(object sender, RoutedEventArgs e)
        {
            if (!(DgEmployees.SelectedItem is Employee emp))
            {
                MessageBox.Show("Выберите сотрудника в таблице.",
                    "Разблокировка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "UPDATE Employees SET IsBlocked=0, FailedAttempts=0 " +
                        "WHERE EmployeeID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", emp.EmployeeID);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show($"Сотрудник {emp.FullName} разблокирован.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка разблокировки:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefreshEmployees_Click(object sender, RoutedEventArgs e)
            => LoadEmployees();

        // ── Timer ────────────────────────────────────────────────────────
        private void StartTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
                TxtTimer.Text = $"Сессия: {(DateTime.Now - _loginTime):hh\\:mm\\:ss}";
            _timer.Start();
        }

        // ── Logout ───────────────────────────────────────────────────────
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            new LoginWindow().Show();
            Close();
        }
    }
}
