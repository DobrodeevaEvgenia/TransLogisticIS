using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using TransLogisticIS.Data;
using TransLogisticIS.ViewModels;

namespace TransLogisticIS
{
    public partial class AuthorizationWindow : Window
    {
        private readonly TransLogisticContext _context;

        public AuthorizationWindow()
        {
            InitializeComponent();
            _context = new TransLogisticContext();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(login))
            {
                StatusText.Text = "Введите логин";
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                StatusText.Text = "Введите пароль";
                return;
            }

            // Блокируем кнопку
            LoginButton.IsEnabled = false;
            StatusText.Text = "Проверка данных...";
            StatusText.Foreground = System.Windows.Media.Brushes.Gray;

            try
            {
                // Поиск пользователя в БД
                var user = await Task.Run(() => _context.Polzovatel
                    .Include(u => u.IdAvtorizaciiNavigation)
                    .Include(u => u.IdTipaPolzovatelyaNavigation)
                    .FirstOrDefault(u => u.IdAvtorizaciiNavigation.Login == login &&
                                         u.IdAvtorizaciiNavigation.Parol == password));

                if (user != null)
                {
                    // Сохраняем пользователя в статическое свойство ViewModel
                    AuthorizationViewModel.SetCurrentUser(
                        user.IdPolzovatelya,
                        login,
                        user.Imya,
                        user.Familiya,
                        user.Otchestvo,
                        user.Email,
                        user.KontaktnyyTelefon,
                        user.IdTipaPolzovatelyaNavigation?.Naimenovanie ?? "Неизвестно",
                        user.IdTipaPolzovatelya ?? 0
                    );

                    MessageBox.Show($"Добро пожаловать, {AuthorizationViewModel.CurrentUser?.FullName}!",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Открываем главное окно
                    var mainWindow = new MainWindow();
                    mainWindow.Show();

                    // Закрываем окно авторизации
                    this.Close();
                }
                else
                {
                    StatusText.Text = "Неверный логин или пароль";
                    StatusText.Foreground = System.Windows.Media.Brushes.Red;
                    PasswordBox.Clear();
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка: {ex.Message}";
                StatusText.Foreground = System.Windows.Media.Brushes.Red;
            }
            finally
            {
                LoginButton.IsEnabled = true;
            }
        }
    }
}
