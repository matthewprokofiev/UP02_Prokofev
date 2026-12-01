using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

namespace UP02_Prokofev
{
    /// <summary>
    /// Окно добавления и редактирования товара
    /// </summary>
    public partial class ProductWindow : Window
    {
        private Product product;
        private string newPhotoFile;

        public ProductWindow(Product selectedProduct)
        {
            InitializeComponent();
            product = selectedProduct;
            cmbCategory.ItemsSource = Entities.GetContext().Category.ToList();
            cmbSupplier.ItemsSource = Entities.GetContext().Supplier.ToList();

            if (product == null)
            {
                Title = "Добавление товара";
                txtIdLabel.Visibility = Visibility.Collapsed;
                txtId.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
                imgPhoto.Source = Product.GetPhoto(null);
            }
            else
            {
                Title = "Редактирование товара";
                LoadProduct();
            }
        }

        private void LoadProduct()
        {
            txtId.Text = product.ProductID.ToString();
            txtArticle.Text = product.Article;
            txtName.Text = product.ProductName;
            cmbCategory.SelectedItem = product.Category;
            txtDescription.Text = product.Description;
            txtManufacturer.Text = product.Manufacturer.ManufacturerName;
            cmbSupplier.SelectedItem = product.Supplier;
            txtPrice.Text = product.Price.ToString();
            txtUnit.Text = product.Unit.UnitName;
            txtQuantity.Text = product.QuantityInStock.ToString();
            txtDiscount.Text = product.Discount.ToString();
            imgPhoto.Source = product.PhotoImage;
        }

        /// <summary>
        /// Проверка заполнения полей
        /// </summary>
        /// <returns>Текст ошибок или пустая строка</returns>
        private string CheckFields()
        {
            StringBuilder errors = new StringBuilder();
            int currentId = 0;
            if (product != null)
                currentId = product.ProductID;

            string article = txtArticle.Text.Trim();
            if (article == "")
                errors.AppendLine("• Введите артикул товара.");
            else if (Entities.GetContext().Product.Any(p => p.Article == article && p.ProductID != currentId))
                errors.AppendLine("• Товар с артикулом " + article + " уже есть, введите другой артикул.");

            if (txtName.Text.Trim() == "")
                errors.AppendLine("• Введите наименование товара.");
            if (cmbCategory.SelectedItem == null)
                errors.AppendLine("• Выберите категорию товара из списка.");
            if (txtManufacturer.Text.Trim() == "")
                errors.AppendLine("• Введите производителя.");
            if (cmbSupplier.SelectedItem == null)
                errors.AppendLine("• Выберите поставщика из списка.");

            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), out price) || price < 0 || price > 99999999.99m)
                errors.AppendLine("• Цена должна быть числом от 0 до 99 999 999,99, например 1500 или 1499,90.");
            else if (Math.Round(price, 2) != price)
                errors.AppendLine("• В цене может быть не больше двух знаков после запятой.");

            if (txtUnit.Text.Trim() == "")
                errors.AppendLine("• Введите единицу измерения, например шт.");

            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
                errors.AppendLine("• Количество на складе должно быть целым числом не меньше 0.");

            int discount;
            if (!int.TryParse(txtDiscount.Text, out discount) || discount < 0 || discount > 100)
                errors.AppendLine("• Скидка должна быть целым числом от 0 до 100.");

            return errors.ToString();
        }

        /// <summary>
        /// ID нового товара: максимальный + 1
        /// </summary>
        /// <returns>Новый ID товара</returns>
        private int GetNewId()
        {
            if (Entities.GetContext().Product.Count() == 0)
                return 1;
            return Entities.GetContext().Product.Max(p => p.ProductID) + 1;
        }

        /// <summary>
        /// Поиск или добавление производителя
        /// </summary>
        /// <param name="name">Название производителя</param>
        /// <returns>Производитель из базы или новый</returns>
        private Manufacturer GetManufacturer(string name)
        {
            Manufacturer manufacturer = Entities.GetContext().Manufacturer.FirstOrDefault(m => m.ManufacturerName == name);
            if (manufacturer == null)
            {
                manufacturer = new Manufacturer();
                manufacturer.ManufacturerName = name;
                Entities.GetContext().Manufacturer.Add(manufacturer);
            }
            return manufacturer;
        }

        /// <summary>
        /// Поиск или добавление единицы измерения
        /// </summary>
        /// <param name="name">Название единицы измерения</param>
        /// <returns>Единица измерения из базы или новая</returns>
        private Unit GetUnit(string name)
        {
            Unit unit = Entities.GetContext().Unit.FirstOrDefault(u => u.UnitName == name);
            if (unit == null)
            {
                unit = new Unit();
                unit.UnitName = name;
                Entities.GetContext().Unit.Add(unit);
            }
            return unit;
        }

        /// <summary>
        /// Уменьшение фото до 300×200 и сохранение в папку images
        /// </summary>
        /// <param name="sourceFile">Путь к выбранному фото</param>
        /// <returns>Имя нового файла в папке images</returns>
        private string SavePhoto(string sourceFile)
        {
            BitmapImage source = Product.LoadImage(sourceFile);
            double scale = Math.Min(300.0 / source.PixelWidth, 200.0 / source.PixelHeight);
            if (scale > 1)
                scale = 1;
            TransformedBitmap photo = new TransformedBitmap(source, new ScaleTransform(scale, scale));

            BitmapEncoder encoder;
            string extension = System.IO.Path.GetExtension(sourceFile).ToLower();
            if (extension == ".png")
            {
                encoder = new PngBitmapEncoder();
            }
            else
            {
                encoder = new JpegBitmapEncoder();
                extension = ".jpg";
            }
            encoder.Frames.Add(BitmapFrame.Create(photo));

            Directory.CreateDirectory(Product.ImagesFolder);
            string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + extension;
            using (FileStream stream = new FileStream(Product.ImagesFolder + fileName, FileMode.Create))
            {
                encoder.Save(stream);
            }
            Debug.WriteLine("Фото " + source.PixelWidth + "×" + source.PixelHeight + " сохранено как " + fileName
                + " " + photo.PixelWidth + "×" + photo.PixelHeight);
            return fileName;
        }

        private void DeletePhoto(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return;
            string path = Product.ImagesFolder + fileName;
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (IOException)
            {
                MessageBox.Show("Не удалось удалить старое фото " + fileName + ". Удалите его из папки images вручную.",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выбор фото товара";
            dialog.Filter = "Изображения (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                imgPhoto.Source = Product.LoadImage(dialog.FileName);
                newPhotoFile = dialog.FileName;
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось открыть файл как изображение.\nВыберите фото в формате JPG или PNG.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string errors = CheckFields();
            if (errors != "")
            {
                MessageBox.Show("Товар не сохранён. Исправьте ошибки:\n\n" + errors,
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNew = product == null;
            if (isNew)
            {
                product = new Product();
                product.ProductID = GetNewId();
                Entities.GetContext().Product.Add(product);
            }
            product.Article = txtArticle.Text.Trim();
            product.ProductName = txtName.Text.Trim();
            product.Category = (Category)cmbCategory.SelectedItem;
            product.Description = txtDescription.Text.Trim();
            product.Manufacturer = GetManufacturer(txtManufacturer.Text.Trim());
            product.Supplier = (Supplier)cmbSupplier.SelectedItem;
            product.Price = decimal.Parse(txtPrice.Text.Replace('.', ','));
            product.Unit = GetUnit(txtUnit.Text.Trim());
            product.QuantityInStock = int.Parse(txtQuantity.Text);
            product.Discount = int.Parse(txtDiscount.Text);

            string oldPhoto = product.Photo;
            string newPhoto = null;
            if (newPhotoFile != null)
            {
                newPhoto = SavePhoto(newPhotoFile);
                product.Photo = newPhoto;
            }

            try
            {
                Entities.GetContext().SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка сохранения товара: " + ex);
                Entities.CancelChanges();
                DeletePhoto(newPhoto);
                if (isNew)
                    product = null;
                MessageBox.Show("Не удалось сохранить товар в базе данных.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (newPhotoFile != null && oldPhoto != product.Photo)
                DeletePhoto(oldPhoto);
            Debug.WriteLine("Товар сохранён: ID " + product.ProductID + ", артикул " + product.Article
                + ", цена " + product.Price + ", скидка " + product.Discount + "%, фото " + product.Photo);

            MessageBox.Show("Товар сохранён.", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (product.OrderProduct.Count > 0)
            {
                string orders = string.Join(", ", product.OrderProduct.Select(op => op.OrderID));
                MessageBox.Show("Товар нельзя удалить, потому что он есть в заказах № " + orders + ".\n" +
                    "Сначала удалите эти заказы или уберите из них товар.",
                    "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Удалить товар «" + product.ProductName + "»?\nОтменить удаление будет нельзя.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes)
                return;

            string photo = product.Photo;
            try
            {
                Entities.GetContext().Product.Remove(product);
                Entities.GetContext().SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка удаления товара: " + ex);
                Entities.CancelChanges();
                MessageBox.Show("Не удалось удалить товар из базы данных.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DeletePhoto(photo);
            Debug.WriteLine("Товар удалён: артикул " + product.Article + ", фото " + photo);
            MessageBox.Show("Товар удалён.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
