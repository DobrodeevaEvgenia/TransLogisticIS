using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using TransLogisticIS.Data;
using TransLogisticIS.ViewModels;

namespace TransLogisticIS
{
    public partial class MainWindow : Window
    {
        private readonly TransLogisticContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new TransLogisticContext();

            // Проверяем, авторизован ли пользователь
            if (AuthorizationViewModel.CurrentUser == null)
            {
                var authWindow = new AuthorizationWindow();
                authWindow.ShowDialog();

                if (AuthorizationViewModel.CurrentUser == null)
                {
                    Application.Current.Shutdown();
                    return;
                }
            }

            // Устанавливаем информацию о пользователе
            UserInfoText.Text = $"{AuthorizationViewModel.CurrentUser?.FullName} ({AuthorizationViewModel.CurrentUser?.UserType})";

            LoadData();

            Title = $"ТрансЛогистик - {AuthorizationViewModel.CurrentUser?.FullName}";
        }

        private void LoadData()
        {
            try
            {
                var users = _context.Polzovatel
                    .Include(u => u.IdAvtorizaciiNavigation)
                    .Include(u => u.IdTipaPolzovatelyaNavigation)
                    .ToList();

                UserGrid.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки выхода из системы
        /// </summary>
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти из системы?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AuthorizationViewModel.Logout();

                // Открываем окно авторизации
                var authWindow = new AuthorizationWindow();
                authWindow.Show();

                // Закрываем текущее окно
                this.Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _context.Dispose();
        }
    }
}