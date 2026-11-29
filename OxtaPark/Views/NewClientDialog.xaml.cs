using System;
using System.Windows;
using OxtaPark.Models;

namespace OxtaPark.Views
{
    /// <summary>
    /// Modal dialog for entering a new client's data.
    /// Sets <see cref="NewClient"/> and <see cref="DialogResult"/> = true on save.
    /// </summary>
    public partial class NewClientDialog : Window
    {
        public Client NewClient { get; private set; }

        public NewClientDialog()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;

            string code      = TxtCode.Text.Trim();
            string fullName  = TxtFullName.Text.Trim();
            string email     = TxtEmail.Text.Trim();
            string address   = TxtAddress.Text.Trim();
            string birthStr  = TxtBirthDate.Text.Trim();
            string passport  = TxtPassport.Text.Trim();
            string phone     = TxtPhone.Text.Trim();

            // Required field validation
            if (string.IsNullOrEmpty(code)     || string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(email)    || string.IsNullOrEmpty(address)  ||
                string.IsNullOrEmpty(birthStr) || string.IsNullOrEmpty(passport))
            {
                ShowError("Заполните все обязательные поля (*).");
                return;
            }

            if (!DateTime.TryParseExact(birthStr, "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime birthDate))
            {
                ShowError("Неверный формат даты рождения. Используйте дд.мм.гггг.");
                return;
            }

            if (birthDate >= DateTime.Today)
            {
                ShowError("Дата рождения должна быть в прошлом.");
                return;
            }

            NewClient = new Client
            {
                ClientCode   = code,
                FullName     = fullName,
                Email        = email,
                Address      = address,
                BirthDate    = birthDate,
                PassportData = passport,
                Phone        = string.IsNullOrEmpty(phone) ? null : phone
            };

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
