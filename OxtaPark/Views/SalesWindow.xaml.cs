using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using OxtaPark.Models;
using OxtaPark.Services;

namespace OxtaPark.Views
{
    /// <summary>
    /// Order entry window for Продавец and Старший смены roles.
    /// Contains two tabs: new order form and orders history.
    /// </summary>
    public partial class SalesWindow : Window
    {
        private readonly Employee        _currentUser;
        private readonly DispatcherTimer _timer     = new DispatcherTimer();
        private readonly DateTime        _loginTime = DateTime.Now;
        private Client                   _selectedClient;

        public SalesWindow(Employee employee)
        {
            InitializeComponent();
            _currentUser = employee;
            TxtRole.Text = $"{employee.FullName}  |  {employee.RoleName}";
            Title = $"Охта Парк — {employee.RoleName}";
            LoadServices();
            LoadAllClients();
            StartTimer();
        }

        // ── Timer ────────────────────────────────────────────────────────
        private void StartTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
                TxtTimer.Text = $"Сессия: {(DateTime.Now - _loginTime):hh\\:mm\\:ss}";
            _timer.Start();
        }

        // ── Services ─────────────────────────────────────────────────────
        private void LoadServices(string search = null)
        {
            try { LbServices.ItemsSource = ServiceService.GetAll(search); }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSearchService_Click(object sender, RoutedEventArgs e)
            => LoadServices(TxtServiceSearch.Text.Trim());

        // ── Clients ──────────────────────────────────────────────────────
        private void LoadAllClients(string search = null)
        {
            try { DgClients.ItemsSource = ClientService.GetAll(search); }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnFindClient_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtClientSearch.Text.Trim();
            if (string.IsNullOrEmpty(query)) return;

            var results = ClientService.GetAll(query);
            if (results.Count == 1)
            {
                SelectClient(results[0]);
            }
            else if (results.Count > 1)
            {
                DgClients.ItemsSource = results;
                MessageBox.Show("Найдено несколько клиентов. Дважды щёлкните нужного в таблице справа.",
                    "Выбор клиента", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Клиент не найден.", "Поиск",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SelectClient(Client c)
        {
            _selectedClient  = c;
            TxtClientInfo.Text = $"{c.FullName}  |  Код: {c.ClientCode}  |  {c.Email}";
            TxtClientSearch.Text = c.ClientCode;
        }

        private void BtnSearchAllClients_Click(object sender, RoutedEventArgs e)
            => LoadAllClients(TxtAllClientsSearch.Text.Trim());

        private void DgClients_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DgClients.SelectedItem is Client c)
                SelectClient(c);
        }

        // ── New client ───────────────────────────────────────────────────
        private void BtnNewClient_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new NewClientDialog { Owner = this };
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    ClientService.Add(dlg.NewClient);
                    SelectClient(dlg.NewClient);
                    LoadAllClients();
                    MessageBox.Show("Клиент успешно добавлен.", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения клиента:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ── Create order ─────────────────────────────────────────────────
        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedClient == null)
            {
                MessageBox.Show("Выберите клиента.", "Оформление заказа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedServices = LbServices.SelectedItems.Cast<Service>().ToList();
            if (selectedServices.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну услугу.", "Оформление заказа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtMinutes.Text.Trim(), out int minutes) || minutes <= 0)
            {
                MessageBox.Show("Укажите корректное время проката (минуты).",
                    "Оформление заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime now = DateTime.Now;
            var order = new Order
            {
                OrderCode     = $"{_selectedClient.ClientCode}/{now:dd.MM.yyyy}",
                CreatedDate   = now.Date,
                CreatedTime   = now.TimeOfDay,
                ClientCode    = _selectedClient.ClientCode,
                Status        = "Новая",
                RentalMinutes = minutes,
                EmployeeID    = _currentUser.EmployeeID,
                Services      = selectedServices
            };

            try
            {
                int id = OrderService.CreateOrder(order);
                MessageBox.Show(
                    $"Заказ №{id} успешно оформлен!\n" +
                    $"Клиент: {_selectedClient.FullName}\n" +
                    $"Услуг: {selectedServices.Count}\n" +
                    $"Время проката: {minutes} мин.",
                    "Заказ создан", MessageBoxButton.OK, MessageBoxImage.Information);

                LbServices.SelectedItems.Clear();
                TxtClientSearch.Clear();
                TxtClientInfo.Text = string.Empty;
                TxtMinutes.Text    = "60";
                _selectedClient    = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания заказа:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── Orders tab ───────────────────────────────────────────────────
        private void TabOrders_GotFocus(object sender, RoutedEventArgs e)
            => LoadOrders();

        private void BtnRefreshOrders_Click(object sender, RoutedEventArgs e)
            => LoadOrders();

        private void LoadOrders()
        {
            try { DgOrders.ItemsSource = OrderService.GetAll(); }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
