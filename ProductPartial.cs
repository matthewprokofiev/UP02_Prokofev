using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP02_Prokofev
{
    public partial class Product
    {
        public const int DiscountLimit = 15;

        public static string ImagesFolder
        {
            get { return AppDomain.CurrentDomain.BaseDirectory + "images\\"; }
        }

        /// <summary>
        /// Цена со скидкой
        /// </summary>
        public decimal FinalPrice
        {
            get { return Math.Round(Price * (100 - Discount) / 100, 2, MidpointRounding.AwayFromZero); }
        }

        /// <summary>
        /// Цвет фона карточки товара
        /// </summary>
        public Brush RowBackground
        {
            get
            {
                if (QuantityInStock == 0)
                    return (Brush)Application.Current.FindResource("NoStockBrush");
                if (Discount > DiscountLimit)
                    return (Brush)Application.Current.FindResource("DiscountBrush");
                return (Brush)Application.Current.FindResource("MainBrush");
            }
        }

        /// <summary>
        /// Цвет текста карточки товара
        /// </summary>
        public Brush RowForeground
        {
            get
            {
                if (QuantityInStock > 0 && Discount > DiscountLimit)
                    return (Brush)Application.Current.FindResource("DiscountTextBrush");
                return (Brush)Application.Current.FindResource("TextBrush");
            }
        }

        public BitmapImage PhotoImage
        {
            get { return GetPhoto(Photo); }
        }

        /// <summary>
        /// Строка для поиска
        /// </summary>
        public string SearchText
        {
            get
            {
                return (Article + " " + ProductName + " " + Description + " " + Category.CategoryName + " "
                    + Manufacturer.ManufacturerName + " " + Supplier.SupplierName + " " + Unit.UnitName).ToLower();
            }
        }

        /// <summary>
        /// Фото товара или заглушка picture.png
        /// </summary>
        /// <param name="fileName">Имя файла из базы</param>
        /// <returns>Фото товара или заглушка</returns>
        public static BitmapImage GetPhoto(string fileName)
        {
            string path = ImagesFolder + fileName;
            if (string.IsNullOrEmpty(fileName) || !File.Exists(path))
                path = ImagesFolder + "picture.png";
            return LoadImage(path);
        }

        /// <summary>
        /// Загрузка картинки без блокировки файла
        /// </summary>
        /// <param name="path">Полный путь к картинке</param>
        /// <returns>Загруженная картинка</returns>
        public static BitmapImage LoadImage(string path)
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(path);
            image.EndInit();
            return image;
        }
    }
}
