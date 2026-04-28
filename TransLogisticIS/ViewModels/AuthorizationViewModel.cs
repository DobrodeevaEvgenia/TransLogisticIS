using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TransLogisticIS.Data;
using TransLogisticIS.Models;
using TransLogisticIS.Services;

namespace TransLogisticIS.ViewModels
{
    public class AuthorizationViewModel : ViewModelBase
    {
        private readonly TransLogisticContext _context;
        private readonly IDialogService _dialogService;

        private string _login;
        private string _captchaInput;
        private string _captchaText;
        private bool _isCaptchaVisible;
        private bool _isLoading;

        /// <summary>
        /// Текущий авторизованный пользователь (статический, доступен из любого места)
        /// </summary>
        public static CurrentUser CurrentUser { get; private set; }

        public AuthorizationViewModel()
        {
            Title = "Авторизация - ТрансЛогистик";
            _context = new TransLogisticContext();
            _dialogService = ServiceContainer.Get<IDialogService>();
            IsCaptchaVisible = true;
            GenerateCaptcha();
        }

        public string Title { get; }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public IGettingPassword GettingPassword { get; set; }

        private string Password => GettingPassword?.GetPassword() ?? string.Empty;

        public string CaptchaInput
        {
            get => _captchaInput;
            set => SetProperty(ref _captchaInput, value);
        }

        public string CaptchaText
        {
            get => _captchaText;
            set => SetProperty(ref _captchaText, value);
        }

        public bool IsCaptchaVisible
        {
            get => _isCaptchaVisible;
            set => SetProperty(ref _isCaptchaVisible, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private void GenerateCaptcha()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            CaptchaText = new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            CaptchaInput = string.Empty;
        }

        public void RefreshCaptcha()
        {
            GenerateCaptcha();
            OnPropertyChanged(nameof(CaptchaText));
            OnPropertyChanged(nameof(CaptchaInput));
        }

        private bool ValidateCaptcha()
        {
            if (!IsCaptchaVisible) return true;
            return string.Equals(CaptchaInput?.Trim().ToUpper(), CaptchaText, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Вход в систему
        /// </summary>
        public bool LoginUser()
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(Login))
            {
                _dialogService.ShowDialog("Введите логин", "Ошибка", DialogType.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                _dialogService.ShowDialog("Введите пароль", "Ошибка", DialogType.Error);
                return false;
            }

            // Проверка капчи
            if (!ValidateCaptcha())
            {
                _dialogService.ShowDialog("Неверный код с картинки", "Ошибка", DialogType.Error);
                RefreshCaptcha();
                return false;
            }

            IsLoading = true;

            try
            {
                // ИСПРАВЛЕННЫЙ ЗАПРОС - используем правильные имена свойств из ваших моделей
                var user = _context.Polzovatel
                    .Include(u => u.IdAvtorizaciiNavigation)      // из Polzovatel.cs
                    .Include(u => u.IdTipaPolzovatelyaNavigation) // из Polzovatel.cs
                    .FirstOrDefault(u => u.IdAvtorizaciiNavigation.Login == Login &&
                                         u.IdAvtorizaciiNavigation.Parol == Password);

                if (user != null)
                {
                    // Создание объекта текущего пользователя
                    CurrentUser = new CurrentUser
                    {
                        Id = user.IdPolzovatelya,
                        Login = Login,
                        FirstName = user.Imya,
                        LastName = user.Familiya,
                        Patronymic = user.Otchestvo,
                        Email = user.Email,
                        Phone = user.KontaktnyyTelefon,
                        UserType = user.IdTipaPolzovatelyaNavigation?.Naimenovanie ?? "Неизвестно",
                        UserTypeId = user.IdTipaPolzovatelya ?? 0
                    };

                    _dialogService.ShowDialog($"Добро пожаловать, {CurrentUser.FullName}!",
                        "Успешный вход", DialogType.Info);
                    return true;
                }
                else
                {
                    _dialogService.ShowDialog("Неверный логин или пароль", "Ошибка", DialogType.Error);
                    RefreshCaptcha();
                    return false;
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowDialog($"Ошибка подключения к базе данных: {ex.Message}",
                    "Ошибка", DialogType.Error);
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        public static void Logout()
        {
            CurrentUser = null;
        }
        /// <summary>
        /// Установка текущего пользователя (вызывается после успешной авторизации)
        /// </summary>
        public static void SetCurrentUser(int id, string login, string firstName, string lastName,
            string patronymic, string email, string phone, string userType, int userTypeId)
        {
            CurrentUser = new CurrentUser
            {
                Id = id,
                Login = login,
                FirstName = firstName,
                LastName = lastName,
                Patronymic = patronymic,
                Email = email,
                Phone = phone,
                UserType = userType,
                UserTypeId = userTypeId
            };
        }
    }
}