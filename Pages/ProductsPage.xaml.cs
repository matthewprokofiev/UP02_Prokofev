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
    /// Страница списка товаров
    /// </summary>
    public partial class ProductsPage : Page
    {
        private bool isLoading = true;

        public ProductsPage()
        {
            InitializeComponent();
            SetRights();
            LoadFilter();
            cmbSort.SelectedIndex = 0;
            isLoading = false;
            UpdateProducts();
        }

        /// <summary>
        /// Доступ к элементам по роли
        /// </summary>
        private void SetRights()
        {
            if (!App.IsManager() && !App.IsAdmin())
            {
                panelTools.Visibility = Visibility.Collapsed;
                btnOrders.Visibility = Visibility.Collapsed;
            }
            if (!App.IsAdmin())
                btnAddProduct.Visibility = Visibility.Collapsed;
        }

        private void LoadFilter()
        {
            List<string> items = new List<string>();
            items.Add("Все диапазоны");
            items.Add("0–11,99%");
            items.Add("12–18,99%");
            items.Add("19% и более");
            cmbFilter.ItemsSource = items;
            cmbFilter.SelectedIndex = 0;
        }

        /// <summary>
        /// Фильтр товаров
        /// </summary>
        /// <param name="products">Список товаров</param>
        /// <returns>Товары по выбранному пункту фильтра</returns>
        private List<Product> ApplyFilter(List<Product> products)
        {
            switch (cmbFilter.SelectedIndex)
            {
                case 1:
                    return products.Where(p => p.Discount < 12).ToList();
                case 2:
                    return products.Where(p => p.Discount >= 12 && p.Discount < 19).ToList();
                case 3:
                    return products.Where(p => p.Discount >= 19).ToList();
                default:
                    return products;
            }
        }

        /// <summary>
        /// Поиск по всем полям товара
        /// </summary>
        /// <param name="products">Список товаров</param>
        /// <returns>Товары, в которых есть все слова поиска</returns>
        private List<Product> ApplySearch(List<Product> products)
        {
            string[] words = txtSearch.Text.ToLower().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
                products = products.Where(p => p.SearchText.Contains(word)).ToList();
            return products;
        }

        /// <summary>
        /// Сортировка товаров
        /// </summary>
        /// <param name="products">Список товаров</param>
        /// <returns>Отсортированный список</returns>
        private List<Product> ApplySort(List<Product> products)
        {
            switch (cmbSort.SelectedIndex)
            {
                case 1:
                    return products.OrderBy(p => p.QuantityInStock).ToList();
                case 2:
                    return products.OrderByDescending(p => p.QuantityInStock).ToList();
                case 3:
                    return products.OrderBy(p => p.Price).ToList();
                case 4:
                    return products.OrderByDescending(p => p.Price).ToList();
                case 5:
                    return products.OrderBy(p => p.Discount).ToList();
                case 6:
                    return products.OrderByDescending(p => p.Discount).ToList();
                default:
                    return products;
            }
        }

        /// <summary>
        /// Обновление списка товаров
        /// </summary>
        private void UpdateProducts()
        {
            if (isLoading)
                return;
            List<Product> products = Entities.GetContext().Product.ToList();
            int allCount = products.Count;
            products = ApplyFilter(products);
            products = ApplySearch(products);
            products = ApplySort(products);
            lvProducts.ItemsSource = products;
            Debug.WriteLine("Список товаров: показано " + products.Count + " из " + allCount + ", поиск «" + txtSearch.Text
                + "», сортировка № " + cmbSort.SelectedIndex + ", фильтр «" + cmbFilter.SelectedItem + "»");
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void OpenProductWindow(Product product)
        {
            ProductWindow window = new ProductWindow(product);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
            UpdateProducts();
        }

        private void LvProducts_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ListViewItem item = ItemsControl.ContainerFromElement(lvProducts, (DependencyObject)e.OriginalSource) as ListViewItem;
            if (item == null || !App.IsAdmin())
                return;
            OpenProductWindow((Product)item.Content);
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            OpenProductWindow(null);
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage());
        }
    }
}
