using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using TransLogisticIS.Data;
using TransLogisticIS.Models;

namespace TransLogisticIS.ViewModels
{
    public class CatalogPageViewModel : PageViewModelBase
    {
        private readonly TransLogisticContext _context;
        private ObservableCollection<Polzovatel> _users;
        private string _searchText;

        public override string Title => "Каталог пользователей";

        public CatalogPageViewModel()
        {
            _context = new TransLogisticContext();
            LoadData();
        }

        /// <summary>
        /// Коллекция пользователей для отображения
        /// </summary>
        public ObservableCollection<Polzovatel> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        /// <summary>
        /// Текст для поиска
        /// </summary>
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    ApplyFilter();
                }
            }
        }

        /// <summary>
        /// Загрузка данных из БД
        /// </summary>
        private void LoadData()
        {
            var users = _context.Polzovatel
                .Include(u => u.IdAvtorizaciiNavigation)
                .Include(u => u.IdTipaPolzovatelyaNavigation)
                .ToList();

            Users = new ObservableCollection<Polzovatel>(users);
        }

        /// <summary>
        /// Применение фильтрации по тексту поиска
        /// </summary>
        private void ApplyFilter()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                // Если поиск пуст - показываем всех
                LoadData();
                return;
            }

            string search = SearchText.ToLower();
            var filtered = _context.Polzovatel
                .Include(u => u.IdAvtorizaciiNavigation)
                .Include(u => u.IdTipaPolzovatelyaNavigation)
                .Where(u => u.Familiya.ToLower().Contains(search) ||
                            u.Imya.ToLower().Contains(search) ||
                            u.Email.ToLower().Contains(search))
                .ToList();

            Users = new ObservableCollection<Polzovatel>(filtered);
        }
    }
}