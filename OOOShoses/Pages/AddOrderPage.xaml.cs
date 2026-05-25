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
    /// Логика взаимодействия для AddOrderPage.xaml
    /// </summary>
    public partial class AddOrderPage : Page
    {
        ShoesDbContex db;
        public AddOrderPage()
        {
            InitializeComponent();
            db = new ShoesDbContex();
            CmbxStatus.ItemsSource = new List<String>() { "Новый", "Завершен" };
            CmbxAddres.ItemsSource = db.PickupPoints.ToList();
            CmbxAddres.DisplayMemberPath = "Address";
            CmbxAddres.SelectedValuePath = "PickupPointId";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                    if (CmbxStatus.SelectedValue == null)
                    {
                        throw new Exception("Выберите статус");
                    }
                    if (CmbxAddres.SelectedValue == null)
                    {
                        throw new Exception("Выберите адрес");
                    }
                    if (Date.SelectedDate == null)
                    {
                        throw new Exception("Выберите дату заказа");
                    }
                    if (DeliverDate.SelectedDate == null)
                    {
                        throw new Exception("Выберите дату доставки");
                    }

                db.Orders.Add(new Order
                {
                    Status = CmbxStatus.Text,
                    PickupPointId = Convert.ToInt32(CmbxAddres.SelectedValue),
                    OrderDate = Date.SelectedDate,
                    DeliveryDate = DeliverDate.SelectedDate,
                });

                    db.SaveChanges();

                    StaticObjects.desktopFrame.Navigate(new OrdersAdminPage());
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }

        }
    }
}
