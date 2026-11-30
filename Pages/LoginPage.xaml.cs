using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Страница входа
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Поиск пользователя по логину и паролю
        /// </summary>
        /// <param name="login">Логин</param>
        /// <param name="password">Пароль</param>
        /// <returns>Пользователь или null, если не найден</returns>
        private User FindUser(string login, string password)
        {
            User user = Entities.GetContext().User.FirstOrDefault(u => u.Login == login);
            if (user == null || user.Password != password)
                return null;
            return user;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = pbPassword.Password;

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль, затем нажмите «Войти».\nБез учётной записи можно войти как гость.",
                    "Вход", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            User user = FindUser(login, password);
            if (user == null)
            {
                Debug.WriteLine("Вход: неверный логин или пароль, логин «" + login + "»");
                MessageBox.Show("Неверный логин или пароль.\nПроверьте раскладку клавиатуры и Caps Lock и введите данные ещё раз.",
                    "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                pbPassword.Password = "";
                return;
            }

            App.CurrentUser = user;
            Debug.WriteLine("Вход: " + user.FullName + ", роль " + user.Role.RoleName);
            NavigationService.Navigate(new ProductsPage());
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            Debug.WriteLine("Вход: гость");
            NavigationService.Navigate(new ProductsPage());
        }
    }
}
