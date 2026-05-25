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
    /// Логика взаимодействия для OrderMenegerPage.xaml
    /// </summary>
    public partial class OrderMenegerPage : Page
    {
        ShoesDbContex db;
        public OrderMenegerPage()
        {
            InitializeComponent();
            db = new ShoesDbContex();
            LbOrders.ItemsSource = db.Orders.ToList();
        }

    }
}
