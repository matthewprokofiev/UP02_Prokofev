using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace UP02_Prokofev
{
    /// <summary>
    /// Окно добавления и редактирования заказа
    /// </summary>
    public partial class OrderWindow : Window
    {
        private Order order;

        public OrderWindow(Order selectedOrder)
        {
            InitializeComponent();
            order = selectedOrder;
            cmbStatus.ItemsSource = Entities.GetContext().OrderStatus.ToList();
            cmbPickupPoint.ItemsSource = Entities.GetContext().PickupPoint.ToList();
            // клиентом может быть любой пользователь
            cmbClient.ItemsSource = Entities.GetContext().User.OrderBy(u => u.FullName).ToList();

            if (order == null)
            {
                Title = "Добавление заказа";
                btnDelete.Visibility = Visibility.Collapsed;
                dpOrderDate.SelectedDate = DateTime.Today;
            }
            else
            {
                Title = "Редактирование заказа № " + order.OrderID;
                LoadOrder();
            }
        }

        /// <summary>
        /// Русская подсказка в пустом поле даты
        /// </summary>
        private void DatePicker_Loaded(object sender, RoutedEventArgs e)
        {
            DatePicker datePicker = (DatePicker)sender;
            DatePickerTextBox textBox = datePicker.Template.FindName("PART_TextBox", datePicker) as DatePickerTextBox;
            if (textBox == null)
                return;
            textBox.ApplyTemplate();
            ContentControl watermark = textBox.Template.FindName("PART_Watermark", textBox) as ContentControl;
            if (watermark != null)
                watermark.Content = "Выберите дату";
        }

        private void LoadOrder()
        {
            txtArticle.Text = order.ArticleText;
            cmbStatus.SelectedItem = order.OrderStatus;
            cmbPickupPoint.SelectedItem = order.PickupPoint;
            dpOrderDate.SelectedDate = order.OrderDate;
            dpDeliveryDate.SelectedDate = order.DeliveryDate;
            cmbClient.SelectedItem = order.User;
        }

        /// <summary>
        /// Разбор строки «артикул, количество, ...»
        /// </summary>
        /// <param name="text">Текст из поля «Артикул»</param>
        /// <param name="errors">Сюда добавляются ошибки ввода</param>
        /// <returns>Позиции заказа</returns>
        private List<OrderProduct> ParseArticles(string text, StringBuilder errors)
        {
            List<OrderProduct> items = new List<OrderProduct>();
            string[] parts = text.Split(',');
            if (text.Trim() == "" || parts.Length % 2 != 0)
            {
                errors.AppendLine("• Введите артикулы и количество через запятую, например: A112T4, 2, G843H5, 1.");
                return items;
            }

            for (int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i].Trim();
                Product product = Entities.GetContext().Product.FirstOrDefault(p => p.Article == article);
                int quantity;
                if (product == null)
                    errors.AppendLine("• Товара с артикулом «" + article + "» нет в списке товаров, проверьте артикул.");
                else if (items.Any(item => item.ProductID == product.ProductID))
                    errors.AppendLine("• Артикул " + article + " указан два раза, оставьте его один раз с общим количеством.");
                else if (!int.TryParse(parts[i + 1].Trim(), out quantity) || quantity <= 0)
                    errors.AppendLine("• Количество товара " + article + " должно быть целым числом больше 0.");
                else
                {
                    OrderProduct item = new OrderProduct();
                    item.ProductID = product.ProductID;
                    item.Product = product;
                    item.Quantity = quantity;
                    items.Add(item);
                }
            }
            return items;
        }

        /// <summary>
        /// Обновление состава заказа
        /// </summary>
        /// <param name="items">Новый состав заказа</param>
        private void UpdateItems(List<OrderProduct> items)
        {
            foreach (OrderProduct old in order.OrderProduct.ToList())
            {
                OrderProduct same = items.FirstOrDefault(item => item.ProductID == old.ProductID);
                if (same == null)
                {
                    Entities.GetContext().OrderProduct.Remove(old);
                }
                else
                {
                    old.Quantity = same.Quantity;
                    items.Remove(same);
                }
            }
            foreach (OrderProduct item in items)
                order.OrderProduct.Add(item);
        }

        /// <summary>
        /// Код получения: максимальный + 1
        /// </summary>
        /// <returns>Новый код получения</returns>
        private int GetNewReceiveCode()
        {
            if (Entities.GetContext().Order.Count() == 0)
                return 1;
            return Entities.GetContext().Order.Max(o => o.ReceiveCode) + 1;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            List<OrderProduct> items = ParseArticles(txtArticle.Text, errors);
            if (cmbStatus.SelectedItem == null)
                errors.AppendLine("• Выберите статус заказа из списка.");
            if (cmbPickupPoint.SelectedItem == null)
                errors.AppendLine("• Выберите адрес пункта выдачи из списка.");
            if (dpOrderDate.SelectedDate == null)
                errors.AppendLine("• Укажите дату заказа.");
            if (dpDeliveryDate.SelectedDate == null)
                errors.AppendLine("• Укажите дату выдачи.");
            else if (dpOrderDate.SelectedDate != null && dpDeliveryDate.SelectedDate < dpOrderDate.SelectedDate)
                errors.AppendLine("• Дата выдачи не может быть раньше даты заказа.");
            if (cmbClient.SelectedItem == null)
                errors.AppendLine("• Выберите клиента из списка.");

            if (errors.Length > 0)
            {
                MessageBox.Show("Заказ не сохранён. Исправьте ошибки:\n\n" + errors.ToString(),
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNew = order == null;
            if (isNew)
            {
                order = new Order();
                order.ReceiveCode = GetNewReceiveCode();
                Entities.GetContext().Order.Add(order);
            }
            order.OrderStatus = (OrderStatus)cmbStatus.SelectedItem;
            order.PickupPoint = (PickupPoint)cmbPickupPoint.SelectedItem;
            order.OrderDate = dpOrderDate.SelectedDate.Value;
            order.DeliveryDate = dpDeliveryDate.SelectedDate.Value;
            order.User = (User)cmbClient.SelectedItem;
            UpdateItems(items);

            try
            {
                Entities.GetContext().SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка сохранения заказа: " + ex);
                Entities.CancelChanges();
                if (isNew)
                    order = null;
                MessageBox.Show("Не удалось сохранить заказ в базе данных.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Debug.WriteLine("Заказ сохранён: № " + order.OrderID + ", код получения " + order.ReceiveCode
                + ", состав " + order.ArticleText + ", статус " + order.OrderStatus.OrderStatusName);
            MessageBox.Show("Заказ сохранён.", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Удалить заказ № " + order.OrderID + "?\nОтменить удаление будет нельзя.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Entities.GetContext().OrderProduct.RemoveRange(order.OrderProduct.ToList());
                Entities.GetContext().Order.Remove(order);
                Entities.GetContext().SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка удаления заказа: " + ex);
                Entities.CancelChanges();
                MessageBox.Show("Не удалось удалить заказ из базы данных.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Debug.WriteLine("Заказ удалён: № " + order.OrderID);
            MessageBox.Show("Заказ удалён.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
