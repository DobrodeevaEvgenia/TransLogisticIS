using System.Windows;
using TransLogisticIS.ViewModels;

namespace TransLogisticIS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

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

            // Обновляем заголовок окна с именем пользователя
            Title = $"ТрансЛогистик - {AuthorizationViewModel.CurrentUser?.FullName} ({AuthorizationViewModel.CurrentUser?.UserType})";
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
                // Вызываем выход из ViewModel
                var mainViewModel = DataContext as MainWindowViewModel;
                mainViewModel?.Logout();

                // Закрываем текущее окно
                this.Close();
            }
        }
    }
}