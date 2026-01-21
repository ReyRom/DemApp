using DemApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DemApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private Frame _frame;
        private User _currentUser;
        public static bool EditPageOpened;
        private List<Product> _allProducts;


        public ProductsPage(Frame frame, User user)
        {
            InitializeComponent();
            _frame = frame;
            _currentUser = user;

            LoadUser();
            LoadProducts();
            LoadSuppliers();
        }

        private void LoadUser()
        {
            UserNameText.Text = _currentUser == null
                ? "Гость"
                : _currentUser.FullName;
        }

        private void LoadProducts()
        {
            using var db = new ShopContext();
            _allProducts =  db.Products.Include(x=>x.Manufacturer).Include(x=>x.Supplier).Include(x=>x.Category).ToList();
            ProductListView.ItemsSource = _allProducts;
        }

        private void LoadSuppliers()
        {
            SupplierFilter.Items.Clear();
            SupplierFilter.Items.Add("Все поставщики");

            using var db = new ShopContext();
            foreach (var supplier in db.Suppliers.Select(s => s.Name))
                SupplierFilter.Items.Add(supplier);

            SupplierFilter.SelectedIndex = 0;
            SortBox.SelectedIndex = 0;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            IEnumerable<Product> result = _allProducts;

            // Поиск
            string search = SearchBox.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(p =>
                    p.Name.ToLower().Contains(search) ||
                    p.Description.ToLower().Contains(search) ||
                    p.Category.Name.ToLower().Contains(search) ||
                    p.Manufacturer.Name.ToLower().Contains(search) ||
                    p.Supplier.Name.ToLower().Contains(search));
            }

            // Фильтр по поставщику
            if (SupplierFilter.SelectedIndex > 0)
            {
                string supplier = SupplierFilter.SelectedItem.ToString();
                result = result.Where(p => p.Supplier.Name == supplier);
            }

            // Сортировка
            switch (SortBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(p => p.Count);
                    break;
                case 2:
                    result = result.OrderByDescending(p => p.Count);
                    break;
            }

            ProductListView.ItemsSource = result.ToList();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new LoginPage(_frame));
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (EditPageOpened) return;

            EditPageOpened = true;
            _frame.Navigate(new EditProductPage(_frame, 0));
        }

        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (EditPageOpened) return;

            if (ProductListView.SelectedItem is Product product)
            {
                EditPageOpened = true;
                _frame.Navigate(new EditProductPage(_frame, product.ProductId));
            }
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new OrdersPage(_frame, _currentUser));
        }

    }
}
