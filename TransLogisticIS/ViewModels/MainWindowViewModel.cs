using System.Collections.ObjectModel;
using System.Linq;
using TransLogisticIS.ViewModels;

namespace TransLogisticIS.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private PageViewModelBase _selectedPage;
        private readonly ObservableCollection<MenuItem> _menuItems;

        public class MenuItem
        {
            public string Title { get; set; }
            public string Icon { get; set; }
            public PageViewModelBase PageViewModel { get; set; }
        }

        public MainWindowViewModel()
        {
            _menuItems = new ObservableCollection<MenuItem>();
            InitializeMenu();
        }

        public ObservableCollection<MenuItem> MenuItems => _menuItems;

        public PageViewModelBase SelectedPage
        {
            get => _selectedPage;
            set => SetProperty(ref _selectedPage, value);
        }

        public string UserName => AuthorizationViewModel.CurrentUser?.FullName ?? "Гость";

        public string UserRole
        {
            get
            {
                var role = AuthorizationViewModel.CurrentUser?.UserType ?? "";
                switch (role)
                {
                    case "Водитель": return "Водитель";
                    case "Диспетчер": return "Диспетчер";
                    case "Логист": return "Логист";
                    case "Механик": return "Механик";
                    case "Администратор": return "Администратор";
                    default: return role;
                }
            }
        }

        private void InitializeMenu()
        {
            var userRoleId = AuthorizationViewModel.CurrentUser?.UserTypeId ?? 0;

            AddMenuItem("Водители", "👥", new DriversPageViewModel());
            AddMenuItem("Каталог", "📇", new CatalogPageViewModel());  // ← НОВЫЙ ПУНКТ

            if (userRoleId == 2 || userRoleId == 3 || userRoleId == 5)
            {
                AddMenuItem("Транспорт", "🚚", new VehiclesPageViewModel());
                AddMenuItem("Рейсы", "📍", new TripsPageViewModel());
            }

            if (userRoleId == 5)
            {
                AddMenuItem("Грузы", "📦", new CargoPageViewModel());
                AddMenuItem("Отчёты", "📊", new ReportsPageViewModel());
                AddMenuItem("Настройки", "⚙️", new SettingsPageViewModel());
            }

            AddMenuItem("О системе", "ℹ️", new InfoPageViewModel());

            if (MenuItems.Count == 0)
            {
                AddMenuItem("Информация", "ℹ️", new InfoPageViewModel());
            }

            SelectedPage = MenuItems.FirstOrDefault()?.PageViewModel;
        }

        private void AddMenuItem(string title, string icon, PageViewModelBase pageViewModel)
        {
            MenuItems.Add(new MenuItem { Title = title, Icon = icon, PageViewModel = pageViewModel });
        }

        public void Logout()
        {
            AuthorizationViewModel.Logout();
            System.Windows.Application.Current.Shutdown();
        }
    }

    public class DriversPageViewModel : PageViewModelBase { public override string Title => "Водители"; }
    public class VehiclesPageViewModel : PageViewModelBase { public override string Title => "Транспорт"; }
    public class TripsPageViewModel : PageViewModelBase { public override string Title => "Рейсы"; }
    public class CargoPageViewModel : PageViewModelBase { public override string Title => "Грузы"; }
    public class ReportsPageViewModel : PageViewModelBase { public override string Title => "Отчёты"; }
    public class SettingsPageViewModel : PageViewModelBase { public override string Title => "Настройки"; }
    public class InfoPageViewModel : PageViewModelBase { public override string Title => "О системе"; }
}