using System.Linq;
using System.Windows;
using TransLogisticIS.Data;

namespace TransLogisticIS
{
    public partial class MainWindow : Window
    {
        private TransLogisticContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new TransLogisticContext();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем данные из таблицы polzovatel (пользователи)
            // ВНИМАНИЕ: название свойства может отличаться!
            // Возможные варианты: Polzovatels, Polzovatel, Polzovateli
            var users = _context.Polzovatel.ToList();  // ← проверьте точное название!
            UserGrid.ItemsSource = users;
        }
    }
}