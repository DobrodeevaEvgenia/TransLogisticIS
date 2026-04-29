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
using TransLogisticIS.ViewModels;

namespace TransLogisticIS.Pages
{
    public partial class CatalogPage : Page
    {
        private CatalogPageViewModel _viewModel;

        public CatalogPage()
        {
            InitializeComponent();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is CatalogPageViewModel vm)
            {
                vm.ResetFilters();
            }
        }
    }
}