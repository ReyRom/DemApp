using DemApp.Models;
using Microsoft.EntityFrameworkCore;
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

namespace DemApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private Frame _frame;
        private User _user;

        public OrdersPage(Frame frame, User user)
        {
            InitializeComponent();
            _frame = frame;
            _user = user;

            LoadOrders();
        }

        private void LoadOrders()
        {
            using var db = new ShopContext();

            OrdersList.ItemsSource = db.ProductInOrders
                .Include(x=>x.Product)
                .Include(x=>x.Order)
                .ThenInclude(o => o.PickUpPoint)
                .ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new EditOrderPage(_frame, null, null));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new ProductsPage(_frame, _user));
        }

        private void OrdersGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrdersList.SelectedItem is ProductInOrder order)
            {
                _frame.Navigate(new EditOrderPage(_frame, order.OrderId, order.ProductId));
            }
        }


    }
}
