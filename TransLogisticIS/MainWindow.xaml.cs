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
            var users = _context.Polzovatel.ToList();
            UsersGrid.ItemsSource = users;
        }
    }
}
