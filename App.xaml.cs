using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;

namespace UP02_Prokofev
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Текущий пользователь, у гостя null
        /// </summary>
        public static User CurrentUser;

        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.Role.RoleName == "Администратор";
        }

        public static bool IsManager()
        {
            return CurrentUser != null && CurrentUser.Role.RoleName == "Менеджер";
        }

        /// <summary>
        /// Русский формат чисел и дат
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("ru-RU")));
            base.OnStartup(e);
        }
    }
}
