using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using TransLogisticIS.Data;
using TransLogisticIS.Models;

namespace TransLogisticIS.ViewModels
{
    public class CatalogPageViewModel : PageViewModelBase
    {
        private readonly TransLogisticContext _context;
        private ObservableCollection<Polzovatel> _users;
        private ObservableCollection<Polzovatel> _allUsers;
        private string _searchText;
        private ObservableCollection<UserTypeFilter> _userTypeFilters;

        public override string Title => "Каталог пользователей";

        /// <summary>
        /// Модель фильтра по типу пользователя (с поддержкой INotifyPropertyChanged)
        /// </summary>
        public class UserTypeFilter : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            public int Id { get; set; }
            public string Name { get; set; }

            private bool _isChecked;
            public bool IsChecked
            {
                get => _isChecked;
                set
                {
                    if (_isChecked != value)
                    {
                        _isChecked = value;
                        OnPropertyChanged();
                    }
                }
            }
        }

        public CatalogPageViewModel()
        {
            _context = new TransLogisticContext();
            LoadData();
            LoadUserTypeFilters();
        }

        public ObservableCollection<Polzovatel> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    ApplyFilters();
                }
            }
        }

        public ObservableCollection<UserTypeFilter> UserTypeFilters
        {
            get => _userTypeFilters;
            set => SetProperty(ref _userTypeFilters, value);
        }

        public bool IsFilterActive
        {
            get
            {
                return !string.IsNullOrWhiteSpace(SearchText) ||
                       (UserTypeFilters?.Any(f => f.IsChecked) ?? false);
            }
        }

        private void LoadData()
        {
            _allUsers = new ObservableCollection<Polzovatel>(
                _context.Polzovatel
                    .Include(u => u.IdAvtorizaciiNavigation)
                    .Include(u => u.IdTipaPolzovatelyaNavigation)
                    .ToList()
            );
            Users = new ObservableCollection<Polzovatel>(_allUsers);
        }

        private void LoadUserTypeFilters()
        {
            var types = _context.TipPolzovatelya.ToList();
            UserTypeFilters = new ObservableCollection<UserTypeFilter>();

            foreach (var type in types)
            {
                UserTypeFilters.Add(new UserTypeFilter
                {
                    Id = type.IdTipaPolzovatelya,
                    Name = type.Naimenovanie,
                    IsChecked = false
                });
            }
        }

        private void ApplyFilters()
        {
            var query = _allUsers.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string search = SearchText.ToLower();
                query = query.Where(u =>
                    (u.Familiya?.ToLower().Contains(search) ?? false) ||
                    (u.Imya?.ToLower().Contains(search) ?? false) ||
                    (u.Email?.ToLower().Contains(search) ?? false));
            }

            var selectedTypes = UserTypeFilters?.Where(f => f.IsChecked).Select(f => f.Id).ToList();
            if (selectedTypes != null && selectedTypes.Any())
            {
                query = query.Where(u => u.IdTipaPolzovatelya.HasValue &&
                                         selectedTypes.Contains(u.IdTipaPolzovatelya.Value));
            }

            Users = new ObservableCollection<Polzovatel>(query);
            OnPropertyChanged(nameof(IsFilterActive));
        }

        public void UpdateFilters()
        {
            ApplyFilters();
        }

        public void ResetFilters()
        {
            SearchText = string.Empty;

            if (UserTypeFilters != null)
            {
                foreach (var filter in UserTypeFilters)
                {
                    filter.IsChecked = false;
                }
            }

            Users = new ObservableCollection<Polzovatel>(_allUsers);
            OnPropertyChanged(nameof(IsFilterActive));
        }
    }
}