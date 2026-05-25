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
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        ShoesDbContex db;
        public AuthorizationPage()
        {
            InitializeComponent();
            db = new ShoesDbContex();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text))
            {
                MessageBox.Show("Вы не верно ввели логин");
                TbLogin.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TbPassword.Text))
            {
                MessageBox.Show("Вы не верно ввели Пароль");
                TbLogin.Focus();
                return;
            }

           User user = db.Users.Where(u=>u.Login == TbLogin.Text).FirstOrDefault();
            if (user == null)
            {
                MessageBox.Show("Такого логина нет в системе","Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (user.Password.Trim() == TbPassword.Text)
            {
                 StaticObjects.user = user;
                StaticObjects.fioLable.Content = user.UserName;

                if (db.Roles.Find(user.RoleId).Name.Trim() == "Администратор")
                {
                    StaticObjects.desktopFrame.Navigate(new AdminPage());
                }
                else if (db.Roles.Find(user.RoleId).Name.Trim() == "Менеджер")
                {
                    StaticObjects.desktopFrame.Navigate(new ManagerPage());
                }
                else if (db.Roles.Find(user.RoleId).Name.Trim() == "Авторизированный клиент")
                {
                    StaticObjects.desktopFrame.Navigate(new ClientPage());
                }
            }
        }

        private void BtnGuestLogin_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new GuestPage());
        }
    }
}
