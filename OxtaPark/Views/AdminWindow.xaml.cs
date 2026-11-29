using System;
using System.Windows;
using System.Windows.Threading;
using OxtaPark.Models;
using OxtaPark.Services;

namespace OxtaPark.Views
{
    /// <summary>
    /// Administrator window – shows login history with login filter.
    /// Only reachable by employees with RoleID = 3 (Администратор).
    /// </summary>
    public partial class AdminWindow : Window
    {
        private readonly Employee        _currentUser;
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private readonly DateTime        _loginTime = DateTime.Now;

        public AdminWindow(Employee employee)
        {
            InitializeComponent();
            _currentUser = employee;
            TxtRole.Text = $"{employee.FullName}  |  {employee.RoleName}";
            LoadHistory();
            StartTimer();
        }

        // ── Data ─────────────────────────────────────────────────────────
        private void LoadHistory(string filter = null)
        {
            try
            {
                DgHistory.ItemsSource = LoginHistoryService.GetAll(filter);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── Timer ────────────────────────────────────────────────────────
        private void StartTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
            {
                TimeSpan elapsed = DateTime.Now - _loginTime;
                TxtTimer.Text = $"Сессия: {elapsed:hh\\:mm\\:ss}";
            };
            _timer.Start();
        }

        // ── Events ───────────────────────────────────────────────────────
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadHistory(TxtFilter.Text.Trim());
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtFilter.Clear();
            LoadHistory();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            new LoginWindow().Show();
            Close();
        }
    }
}
