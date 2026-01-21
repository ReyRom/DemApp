using DemApp.Models;
using System.Windows;
using System.Windows.Controls;

namespace DemApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private Frame _frame;
        public LoginPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            using var db = new ShopContext();

            var user = db.Users.FirstOrDefault(u =>
                u.Login == LoginBox.Text &&
                u.Password == PasswordBox.Password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _frame.Navigate(new ProductsPage(_frame, user));
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new ProductsPage(_frame, null));
        }
    }
}
