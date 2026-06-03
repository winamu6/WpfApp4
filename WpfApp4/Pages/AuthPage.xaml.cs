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
using WpfApp4.Code;

namespace WpfApp4.Pages
{
    /// <summary>
    /// Interaction logic for AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        DbContext db;
        public AuthPage()
        {
            InitializeComponent();
            db = new DbContext;
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text))
            {
                MessageBox.Show("Вы не ввели логин");
                TbLogin.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TbPassword.Text))
            {
                MessageBox.Show("Вы не ввели пароль");
                TbPassword.Focus();
                return;
            }

            User user = db.Users.Where(user u => u.UserName.Trim() == TbLogin.Text.Trim()).FirstOrDefault();

            if (user == null)
            {
                MessageBox.Show("Такого логина нет", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            } else if (user.Password.Trim() == TbPassword.Text.Trim()) 
            {
                StaticObjects.user = user;
                StaticObjects.FioLabel.Content = user.Name;
                
                if(db.Roles.Find(user.RoleId).Name.Trim() == "Администратор")
                {
                    StaticObjects.DesktopFrame.Navigate(new AdminPage());
                }
                else if (db.Roles.Find(user.RoleId).Name.Trim() == "Менеджер")
                {
                    StaticObjects.DesktopFrame.Navigate(new ManagerPage());
                }
                else if (db.Roles.Find(user.RoleId).Name.Trim() == "Авторизованный клиент")
                {
                    StaticObjects.DesktopFrame.Navigate(new ClientPage());
                }
            }
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.DesktopFrame.Navigate(new GuestPage());
        }
    }
}
