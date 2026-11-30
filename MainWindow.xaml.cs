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
using UP02_Prokofev.Pages;

namespace UP02_Prokofev
{
    /// <summary>
    /// Главное окно: шапка и фрейм со страницами
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        /// <summary>
        /// Обновление шапки окна после перехода
        /// </summary>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            Page page = MainFrame.Content as Page;
            Title = page.Title;
            txtTitle.Text = page.Title;

            if (page is LoginPage)
            {
                ClearHistory();
                txtUser.Text = "";
                btnExit.Visibility = Visibility.Collapsed;
            }
            else
            {
                if (App.CurrentUser == null)
                    txtUser.Text = "Гость";
                else
                    txtUser.Text = App.CurrentUser.FullName;
                btnExit.Visibility = Visibility.Visible;
            }

            if (page is OrdersPage)
                btnBack.Visibility = Visibility.Visible;
            else
                btnBack.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Очистка истории переходов после выхода
        /// </summary>
        private void ClearHistory()
        {
            while (MainFrame.CanGoBack)
                MainFrame.RemoveBackEntry();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            MainFrame.Navigate(new LoginPage());
        }
    }
}
