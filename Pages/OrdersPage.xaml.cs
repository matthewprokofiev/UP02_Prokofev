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

namespace UP02_Prokofev.Pages
{
    /// <summary>
    /// Interaction logic for OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            if (!App.IsAdmin())
                btnAddOrder.Visibility = Visibility.Collapsed;
            UpdateOrders();
        }

        private void UpdateOrders()
        {
            lvOrders.ItemsSource = Entities.GetContext().Order.ToList();
        }

        private void OpenOrderWindow(Order order)
        {
            OrderWindow window = new OrderWindow(order);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
            UpdateOrders();
        }

        private void LvOrders_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ListViewItem item = ItemsControl.ContainerFromElement(lvOrders, (DependencyObject)e.OriginalSource) as ListViewItem;
            if (item == null || !App.IsAdmin())
                return;
            OpenOrderWindow((Order)item.Content);
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            OpenOrderWindow(null);
        }
    }
}
