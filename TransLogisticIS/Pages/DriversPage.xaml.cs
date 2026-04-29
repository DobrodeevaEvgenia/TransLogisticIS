using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using TransLogisticIS.Data;

namespace TransLogisticIS.Pages
{
    public partial class DriversPage : Page
    {
        private readonly TransLogisticContext _context;

        public DriversPage()
        {
            InitializeComponent();
            _context = new TransLogisticContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем только пользователей с типом "Водитель" (ID_tipa_polzovatelya = 1)
                var drivers = _context.Polzovatel
                    .Include(d => d.IdAvtorizaciiNavigation)
                    .Include(d => d.IdTipaPolzovatelyaNavigation)
                    .Where(d => d.IdTipaPolzovatelya == 1) // 1 = Водитель
                    .ToList();

                DriversGrid.ItemsSource = drivers;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки: {ex.Message}",
                    "Ошибка", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
