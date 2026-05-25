using OOOShoses.Codes;
using OOOShoses.Pages;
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
using System.Windows.Shapes;

namespace OOOShoses.Windows
{
    /// <summary>
    /// Логика взаимодействия для Desktop.xaml
    /// </summary>
    public partial class Desktop : Window
    {
        public Desktop()
        {
            InitializeComponent();
            StaticObjects.desktopFrame = DesktopFrame;
            DesktopFrame.Navigate(new AuthorizationPage());
            StaticObjects.fioLable = LoginInfo;
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!StaticObjects.desktopFrame.CanGoBack)
            {
                MessageBox.Show("Мы на главной");
            }
            else
            {
                StaticObjects.desktopFrame.GoBack();
            }
        }

        private void ToDesktopBtn_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new AuthorizationPage());
        }
    }
}
