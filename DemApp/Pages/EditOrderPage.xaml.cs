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
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        private Frame _frame;
        private ProductInOrder _productInOrder;
        private List<PickUpPoint> _pickupPoints;

        public EditOrderPage(Frame frame, int? orderId, int? productId)
        {
            InitializeComponent();
            _frame = frame;

            LoadLists();

            if (orderId.HasValue && productId.HasValue)
                LoadOrder(orderId.Value, productId.Value);
            else
                _productInOrder = new ProductInOrder();
        }

        private void LoadLists()
        {
            StatusBox.ItemsSource = new[]
            {
                "Новый",
                "Завершен"
            };

            using var db = new ShopContext();
            PickUpPointBox.ItemsSource = _pickupPoints = db.PickUpPoints.ToList();
        }
        private void LoadOrder(int orderId, int productId)
        {
            using var db = new ShopContext();

            _productInOrder = db.ProductInOrders.Include(x=>x.Product).Include(x=>x.Order).ThenInclude(x=>x.PickUpPoint).First(o => o.OrderId == orderId && o.ProductId == productId);

            ArticleBox.Text = _productInOrder.Product.Article;
            StatusBox.SelectedItem = _productInOrder.Order.Status;
            PickUpPointBox.SelectedIndex = _pickupPoints.FindIndex(x=>x.PickUpPointId == _productInOrder.Order.PickUpPointId);
            OrderDatePicker.SelectedDate = _productInOrder.Order.OrderDate;
            ShipDatePicker.SelectedDate = _productInOrder.Order.ShipDate;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using var db = new ShopContext();
            _productInOrder.Product = db.Products.FirstOrDefault(x => x.Article == ArticleBox.Text);
            if (_productInOrder.Product != null)
            {
                MessageBox.Show("Указанный артикул не существует");
                return;
            }

            _productInOrder.Order.Status = StatusBox.SelectedItem?.ToString();
            _productInOrder.Order.OrderDate = OrderDatePicker.SelectedDate.Value;
            _productInOrder.Order.ShipDate = ShipDatePicker.SelectedDate.Value;
            _productInOrder.Order.PickUpPointId =
                ((PickUpPoint)PickUpPointBox.SelectedItem).PickUpPointId;

            if (db.ProductInOrders.Any(o => o.OrderId == _productInOrder.OrderId && o.ProductId == _productInOrder.ProductId))
            {
                db.Orders.Update(_productInOrder.Order);
                db.ProductInOrders.Update(_productInOrder);
            }
            else
            {
                db.Orders.Add(_productInOrder.Order);
                db.ProductInOrders.Add(_productInOrder);
            }
            db.SaveChanges();
            Back();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            using var db = new ShopContext();

            db.ProductInOrders.Remove(_productInOrder);
            db.SaveChanges();

            Back();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Back();
        }

        private void Back()
        {
            _frame.Navigate(new OrdersPage(_frame, null));
        }

    }
}
