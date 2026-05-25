using OOOShoses.Codes;
using OOOShoses.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace OOOShoses.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        ShoesDbContex db;
        private string searchText;
        private string selectedSortOptions;
        private string selectedSupplierSortOptions;
        private ICollectionView productView; 

        public AdminPage()
        {
            InitializeComponent();
            DataContext = this;
            SelectedSortOptions = SortOptions[0];
            SelectedSupplierSortOptions = SupplierSortOptions[0];
            foreach (var item in db.Supplieres) {
                SupplierSortOptions.Add(item.Name.Trim());
            }
            LoadData();
        }

        private void DtGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value; 
                LoadData();
            }
        }

        public List<string> SortOptions { get; } = new List<string>
        {
            "По умолчанию",
            "По количеству (возрастание)",
            "По колличеству (убывание)"
        };

        public string SelectedSortOptions
        {
            get => selectedSortOptions;
            set
            {
                selectedSortOptions = value;
                ApplySorting();
            }
        }
        public List<string> SupplierSortOptions { get; } = new List<string>
        {
            "Все поставщики"
        };

        public string SelectedSupplierSortOptions
        {
            get => selectedSupplierSortOptions;
            set
            {
                selectedSupplierSortOptions = value;
                LoadData();
            }
        }

        private void LoadData()
        {
            try
            {
                db = new ShoesDbContex();
                productView = CollectionViewSource.GetDefaultView(FilteredProducts());

                LbProducts.ItemsSource = productView;

                ApplySorting();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        //Метод сортировки коллекции

        private void ApplySorting()
        {
            if (productView == null)
                return;

            productView.SortDescriptions.Clear();

            switch (SelectedSortOptions)
            {
                case "По количеству (возрастание)":
                    productView.SortDescriptions.Add(new SortDescription("Quantity", ListSortDirection.Ascending));
                    break;
                case "По колличеству (убывание)":
                    productView.SortDescriptions.Add(new SortDescription("Quantity", ListSortDirection.Descending));
                    break;
            }
        }

        //Метод возвращающий коллекцию найденных товаров

        private List<Product> FilteredProducts()
        {
            var supplierId = db.Supplieres.Where( s => s.Name == SelectedSupplierSortOptions).FirstOrDefault()?.SupplierId;
            if (SelectedSupplierSortOptions != "Все поставщики" && !string.IsNullOrEmpty(SearchText)) {

                return db.Products.Where( p => p.SupplierId == supplierId && p.Title.ToLower().Contains(SearchText.ToLower()) ||
                p.SupplierId == supplierId && p.C_Description.ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else if (SelectedSupplierSortOptions != "Все поставщики" && string.IsNullOrEmpty(SearchText))
            {
                return db.Products.Where(p=>p.SupplierId == supplierId).ToList();
            }
            else if (SelectedSupplierSortOptions == "Все поставщики" && !string.IsNullOrEmpty(SearchText))
            {
                return db.Products.Where(p=> p.Title.ToLower().Contains(SearchText.ToLower()) ||
                p.C_Description.ToLower().Contains(SearchText.ToLower())).ToList();

            }
            else
            {
                return db.Products.ToList();
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new AddProduct());
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void LbProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new EditProduct(LbProducts.SelectedItem as Product));
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            Product deleteProduct = db.Products.Find(((sender as Button).DataContext as Product).ProductId);

            if(db.OrderDetails.Where(p=>p.ProductId == deleteProduct.ProductId).Any())
            {
                MessageBox.Show("Невозможно удалить, товар используется в заказе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (MessageBox.Show("Удалить?", "Удаление товара", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                db.Products.Remove(deleteProduct);
                db.SaveChanges();
                LoadData();
            }
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new OrdersAdminPage());

        }
    }
}
