using Login.Classes;
using Login.Models;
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
    /// Логика взаимодействия для RegistrationPage.xaml
    /// </summary>
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        private void RegistrationClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Login.Text))
            {
                MessageBox.Show("Ввведите Логин", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            if (string.IsNullOrWhiteSpace(Password.Text))
            {
                MessageBox.Show("Ввведите Пароль", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            if (Password.Text != RetryPassword.Text)
            {
                MessageBox.Show("Пароль должен совпадать", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            User user = new User();
            user.ID = Guid.NewGuid();
            user.Login = Login.Text;
            
            user.PasswordHash = PasswordHasher.HashPassword(Password.Text);

            user.RoleID = 2;

            DB.context.User.Add(user);
            DB.context.SaveChanges();

            CurrentUser.Login = Login.Text;
            CurrentUser.RoleID = (int)user.RoleID;

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            var window = Window.GetWindow(this);
            window.Close();
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
