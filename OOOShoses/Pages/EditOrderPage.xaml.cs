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
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        Order order;
        ShoesDbContex db;
        public EditOrderPage(Order order)
        {
            InitializeComponent();
            this.order = order;
            db = new ShoesDbContex();
            OrderLoadDate();
        }

        private void OrderLoadDate()
        {
            CmbxStatus.ItemsSource = new List<String>() { "Новый", "Завершен"};
            CmbxAddres.ItemsSource = db.PickupPoints.ToList();
            CmbxAddres.DisplayMemberPath = "Address";
            CmbxAddres.SelectedValuePath = "PickupPointId";

            if (order != null)
            {
                LblОrder.Content = order.OrderId;
                CmbxStatus.Text = order.Status;
                CmbxAddres.Text = db.PickupPoints.Find(order.PickupPointId).Address;
                Date.SelectedDate = Convert.ToDateTime(order.OrderDate);
                DeliverDate.SelectedDate = Convert.ToDateTime(order.DeliveryDate);

            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Order editOrder = db.Orders.Find(order.OrderId);

                if (editOrder != null)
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


                    editOrder.Status = CmbxStatus.SelectedValue.ToString();
                    editOrder.PickupPointId = Convert.ToInt32(CmbxAddres.SelectedValue);

                    editOrder.OrderDate = Date.SelectedDate;
                    editOrder.DeliveryDate = DeliverDate.SelectedDate;

                    db.SaveChanges();

                    StaticObjects.desktopFrame.Navigate(new OrdersAdminPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }

        }
    }
}
