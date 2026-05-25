using OOOShoses.Codes;
using OOOShoses.Data;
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

namespace OOOShoses.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersAdminPage.xaml
    /// </summary>
    public partial class OrdersAdminPage : Page
    {
        ShoesDbContex db;
        public OrdersAdminPage()
        {
            InitializeComponent();
            db = new ShoesDbContex();
            LbOrders.ItemsSource = db.Orders.ToList();
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {

            Order deleteOrder = db.Orders.Find(((sender as Button).DataContext as Order).OrderId);

            if (MessageBox.Show("Удалить?", " Удаление заказа", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                db.Orders.Remove(deleteOrder);
                db.SaveChanges();
                StaticObjects.desktopFrame.Navigate(new OrdersAdminPage());
            }

        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new AddOrderPage());

        }

        private void LbOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new EditOrderPage(LbOrders.SelectedItem as Order));

        }
    }
}
