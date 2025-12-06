using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace SimpleRegistrationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Валидация возраста (только цифры)
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            string name = NameTextBox.Text.Trim();
            string ageText = AgeTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Проверка имени
            if (string.IsNullOrEmpty(name))
            {
                ShowError("Введите имя");
                NameTextBox.Focus();
                return;
            }

            // Проверка возраста
            if (string.IsNullOrEmpty(ageText))
            {
                ShowError("Введите возраст");
                AgeTextBox.Focus();
                return;
            }

            if (!int.TryParse(ageText, out int age))
            {
                ShowError("Возраст должен быть числом");
                AgeTextBox.Focus();
                AgeTextBox.SelectAll();
                return;
            }

            if (age < 1 || age > 120)
            {
                ShowError("Введите корректный возраст (1–120)");
                AgeTextBox.Focus();
                AgeTextBox.SelectAll();
                return;
            }

            // Проверка пароля
            if (string.IsNullOrEmpty(password))
            {
                ShowError("Введите пароль");
                PasswordBox.Focus();
                return;
            }

            if (password.Length < 6)
            {
                ShowError("Пароль должен содержать минимум 6 символов");
                PasswordBox.Focus();
                PasswordBox.SelectAll();
                return;
            }

            // Успешная регистрация
            MessageBox.Show($"Регистрация успешна!\n\nИмя: {name}\nВозраст: {age}",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // Очистка полей
            ClearFields();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;
        }

        private void ClearFields()
        {
            NameTextBox.Clear();
            AgeTextBox.Clear();
            PasswordBox.Clear();
            NameTextBox.Focus();
            HideError();
        }
    }
}