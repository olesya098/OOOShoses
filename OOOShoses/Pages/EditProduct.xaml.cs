using Microsoft.Win32;
using OOOShoses.Codes;
using OOOShoses.Data;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace OOOShoses.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditProduct.xaml
    /// </summary>
    public partial class EditProduct : Page
    {
        ShoesDbContex db;
        string dirName = AppDomain.CurrentDomain.BaseDirectory + "Resourсes\\";
        DirectoryInfo directory;
        Product product;

        public EditProduct(Product product)
        {
            InitializeComponent();
            db = new ShoesDbContex();
            directory = new DirectoryInfo(dirName);
            this.product = product;
            LoadProductData();

        }

        private void LoadProductData()
        {
            var categories = db.Categories.ToList();
            foreach (var category in categories)
            {
                if (category.Name != null)
                {
                    category.Name = category.Name.Trim();
                }

            }

            CmbxCategory.ItemsSource = categories;
            CmbxCategory.DisplayMemberPath = "Name";
            CmbxCategory.SelectedValuePath = "CategoryId";

            CmbxManufacturer.ItemsSource = db.Manufacturers.ToList();
            CmbxManufacturer.DisplayMemberPath = "Name";
            CmbxManufacturer.SelectedValuePath = "ManufacturerId";

            CmbxSupplier.ItemsSource = db.Supplieres.ToList();
            CmbxSupplier.DisplayMemberPath = "Name";
            CmbxSupplier.SelectedValuePath = "SupplierId";

            if (product != null)
            {
                LblProduct.Content = product.ProductId.ToString();
                TbArticle.Text = product.Article;
                TbDescription.Text = product.C_Description;
                TbDiscount.Text = product.Discount.ToString();
                TbTitle.Text = product.Title;
                TbArticle.Text = product.Article;
                TbUntils.Text = product.Units_;
                TbPrice.Text = product.Price.ToString();
                TbQuantity.Text = product.Quantity.ToString();
                CmbxCategory.Text = db.Categories.Find(product.CategoryId).Name;
                CmbxManufacturer.Text = db.Manufacturers.Find(product.ManufacturerId).Name;
                CmbxSupplier.Text = db.Supplieres.Find(product.SupplierId).Name;
                MainImage.Source = (product.Photo != null) ? new BitmapImage(new Uri($"{dirName}/{product.Photo}")) : null;
                MainImage.Tag = product.Photo;
            }
        }

        private void BtnImageAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файл изображений|*.jpg;*.jpeg;*.png;*.gif;*.tif;";

            if (openFileDialog.ShowDialog() == true)
            {
                string sourceImagePath = openFileDialog.FileName;
                try
                {
                    using (var fileStream = new FileStream(sourceImagePath, FileMode.Open, FileAccess.Read))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.StreamSource = fileStream;
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();

                        if (bitmap.PixelWidth > 300 || bitmap.PixelHeight > 200)
                        {
                            MessageBox.Show($"Размер картинки привышает 300х200", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    string targetImagePath = null;
                    string fileName = Path.GetFileName(sourceImagePath);
                    if (sourceImagePath != null)
                    {
                        targetImagePath = $"{dirName}{fileName}";
                    }
                    if (!directory.Exists)
                    {
                        directory.Create();
                    }
                    if (sourceImagePath != null && targetImagePath != null)
                    {
                        File.Copy(sourceImagePath, targetImagePath, true);
                    }

                    MainImage.Source = new BitmapImage(new Uri($"{dirName}/{fileName}"));
                    MainImage.Tag = fileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Product editProduct = db.Products.Find(product.ProductId);

                if (string.IsNullOrWhiteSpace(TbArticle.Text))
                {
                    throw new Exception("Артикул не может быть пустым");
                }
                if (string.IsNullOrWhiteSpace(TbTitle.Text))
                {
                    throw new Exception("Название не может быть пустым");
                }
                if (string.IsNullOrWhiteSpace(TbUntils.Text))
                {
                    throw new Exception("Ед изм не может быть пустым");
                }
                if (string.IsNullOrWhiteSpace(TbDescription.Text))
                {
                    throw new Exception("Описание не может быть пустым");

                }
                if (CmbxCategory.SelectedValue == null)
                {
                    throw new Exception("Выберите категорию");
                }
                if (CmbxManufacturer.SelectedValue == null)
                {
                    throw new Exception("Выберите производителя");
                }
                if (CmbxSupplier.SelectedValue == null)
                {
                    throw new Exception("Выберите поставщика");
                }

                if (!double.TryParse(TbPrice.Text, out double price) || price <= 0)
                {
                    throw new Exception("цена должна быть положительной");

                }
                if (!int.TryParse(TbQuantity.Text, out int quantity) || quantity < 0)
                {
                    throw new Exception("колличество должно быть положительным");

                }
                if (!int.TryParse(TbDiscount.Text, out int discount) || discount < 0 || discount > 100)
                {
                    throw new Exception("Скидка должна быть положительной от0 до 100%");

                }
                editProduct.Article = TbArticle.Text.Trim();
                editProduct.Title = TbTitle.Text.Trim();
                editProduct.Units_ = TbUntils.Text.Trim();
                editProduct.Price = price;
                editProduct.Quantity = quantity;
                editProduct.Discount = discount;
                editProduct.SupplierId = Convert.ToInt32(CmbxSupplier.SelectedValue);
                editProduct.ManufacturerId = Convert.ToInt32(CmbxManufacturer.SelectedValue);
                editProduct.CategoryId = Convert.ToInt32(CmbxCategory.SelectedValue);
                editProduct.C_Description = TbDescription.Text.Trim();
                editProduct.Photo = MainImage.Tag.ToString();

                db.SaveChanges();

                Clear();

                StaticObjects.desktopFrame.Navigate(new AdminPage());

            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.InnerException?.Message
                    ?? ex.InnerException?.Message
                    ?? ex.Message;
                MessageBox.Show($"Ошибка: {inner}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }

        private void Clear()
        {
            TbArticle.Text = string.Empty;
            TbTitle.Text = string.Empty;
            TbDescription.Text = string.Empty;
            TbDiscount.Text = string.Empty;
            TbPrice.Text = string.Empty;
            TbQuantity.Text = string.Empty;
            TbUntils.Text = string.Empty;
            CmbxCategory.Text = string.Empty;
            CmbxManufacturer.Text = string.Empty;
            CmbxSupplier.Text = string.Empty;
            MainImage.Source = null;
            MainImage.Tag = null;
        }
    }
}
