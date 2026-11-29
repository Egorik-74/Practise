using System;
using System.Windows;
using System.Windows.Threading;
using OxtaPark.Models;
using OxtaPark.Services;

namespace OxtaPark.Views
{
    /// <summary>
    /// Login window shown at application startup.
    /// Implements: captcha, masked password, failed-attempt blocking,
    /// session timer, role-based window routing.
    /// </summary>
    public partial class LoginWindow : Window
    {
        // ── Fields ──────────────────────────────────────────────────────
        private string          _captchaCode;
        private readonly DispatcherTimer _sessionTimer = new DispatcherTimer();
        private DateTime        _sessionStart;

        // ── Constructor ─────────────────────────────────────────────────
        public LoginWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
            StartSessionTimer();
        }

        // ── CAPTCHA ──────────────────────────────────────────────────────
        private void GenerateCaptcha()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rng = new Random();
            char[] code = new char[5];
            for (int i = 0; i < code.Length; i++)
                code[i] = chars[rng.Next(chars.Length)];
            _captchaCode = new string(code);
            // Insert spaces between chars for readability
            TxtCaptchaDisplay.Text = string.Join(" ", code);
        }

        private void BtnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            TxtCaptchaInput.Clear();
        }

        // ── Session timer ────────────────────────────────────────────────
        private void StartSessionTimer()
        {
            _sessionStart = DateTime.Now;
            _sessionTimer.Interval = TimeSpan.FromSeconds(1);
            _sessionTimer.Tick += (s, e) =>
            {
                TimeSpan elapsed = DateTime.Now - _sessionStart;
                TxtTimer.Text = $"Время на странице: {elapsed:mm\\:ss}";
            };
            _sessionTimer.Start();
        }

        // ── Login ────────────────────────────────────────────────────────
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            string login    = TxtLogin.Text.Trim();
            string password = PbPassword.Password;
            string captcha  = TxtCaptchaInput.Text.Trim().ToUpperInvariant();

            // Basic input validation
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль.");
                return;
            }

            // Captcha check
            if (!captcha.Equals(_captchaCode, StringComparison.OrdinalIgnoreCase))
            {
                ShowError("Неверный код с картинки. Попробуйте ещё раз.");
                GenerateCaptcha();
                TxtCaptchaInput.Clear();
                return;
            }

            try
            {
                Employee emp = AuthService.Login(login, password);
                _sessionTimer.Stop();
                OpenMainWindow(emp);
            }
            catch (AuthException ex)
            {
                ShowError(ex.Message);
                GenerateCaptcha();
                TxtCaptchaInput.Clear();
                PbPassword.Clear();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка соединения с базой данных:\n{ex.Message}");
            }
        }

        // ── Route to role-specific window ────────────────────────────────
        private void OpenMainWindow(Employee emp)
        {
            Window next;
            switch (emp.RoleID)
            {
                case 3: // Администратор
                    next = new AdminWindow(emp);
                    break;
                case 2: // Старший смены
                case 1: // Продавец
                    next = new SalesWindow(emp);
                    break;
                default:
                    ShowError("Неизвестная роль пользователя.");
                    return;
            }
            next.Show();
            Close();
        }

        // ── Enter key support ────────────────────────────────────────────
        public void TxtLogin_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter) PbPassword.Focus();
        }

        public void PbPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter) TxtCaptchaInput.Focus();
        }

        public void TxtCaptchaInput_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter) BtnLogin_Click(sender, e);
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            TxtError.Visibility = Visibility.Collapsed;
        }
    }
}
