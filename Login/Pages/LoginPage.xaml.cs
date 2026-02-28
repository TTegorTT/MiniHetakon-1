using Login.Classes;
using Login.Models;
using Login.Windows;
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

namespace Login.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Login.Text))
            {
                MessageBox.Show("Ввведите Логин", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(Password.Text))
            {
                MessageBox.Show("Ввведите Пароль", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var user = DB.context.User.FirstOrDefault(u => u.Login == Login.Text);
            if (user == null)
            {
                MessageBox.Show("Пользователя с таким логином не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            var hashPassword = user.PasswordHash;
            if(PasswordHasher.VerifyPassword(Password.Text, hashPassword))
            {
                CurrentUser.Login = Login.Text;
                CurrentUser.RoleID = (int)user.RoleID;
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                var window = Window.GetWindow(this);
                window.Close();
            }
            else
            {
                MessageBox.Show("Неверный пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private void RegistrationClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegistrationPage());
        }
    }
}
