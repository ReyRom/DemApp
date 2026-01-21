using DemApp.Models;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace DemApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        private Frame _frame;
        private Product _product;
        private string _newImagePath;

        public EditProductPage(Frame frame, int productId)
        {
            InitializeComponent();
            _frame = frame;

            LoadLists();

            if (productId != 0)
                LoadProduct(productId);
            else
                _product = new Product();
        }

        private void LoadLists()
        {
            using var db = new ShopContext();

            CategoryBox.ItemsSource = db.Categories.ToList();
            ManufacturerBox.ItemsSource = db.Manufacturers.ToList();
            SupplierBox.ItemsSource = db.Suppliers.ToList();
        }

        private void LoadProduct(int productId)
        {
            using var db = new ShopContext();

            _product = db.Products.First(p => p.ProductId == productId);

            NameBox.Text = _product.Name;
            DescriptionBox.Text = _product.Description;
            PriceBox.Text = _product.Price.ToString();
            UnitBox.Text = _product.Unit;
            QuantityBox.Text = _product.Count.ToString();
            DiscountBox.Text = _product.Discount.ToString();

            ProductImage.Source = new BitmapImage(new Uri(_product.PhotoPath, UriKind.Absolute));
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image (*.png;*.jpg)|*.png;*.jpg";

            if (dialog.ShowDialog() != true)
                return;

            var image = new BitmapImage(new Uri(dialog.FileName));

            var folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
            Directory.CreateDirectory(folder);

            _newImagePath = Path.Combine(folder, Path.GetFileName(dialog.FileName));
            File.Copy(dialog.FileName, _newImagePath, true);

            ProductImage.Source = image;
        }


        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using var db = new ShopContext();

            _product.Name = NameBox.Text;
            _product.Description = DescriptionBox.Text;
            _product.Price = decimal.Parse(PriceBox.Text);
            _product.Unit = UnitBox.Text;
            _product.Count = int.Parse(QuantityBox.Text);
            _product.Discount = int.Parse(DiscountBox.Text);

            if (_newImagePath != null)
            {
                _product.Photo = Path.GetFileName(_newImagePath);
            }

            if (db.Products.Any(p => p.ProductId == _product.ProductId))
                db.Products.Update(_product);
            else
                db.Products.Add(_product);

            db.SaveChanges();

            Back();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            using var db = new ShopContext();

            bool inOrder = db.ProductInOrders
                .Any(p => p.ProductId == _product.ProductId);

            if (inOrder)
            {
                MessageBox.Show("Товар используется в заказе");
                return;
            }

            db.Products.Remove(_product);
            db.SaveChanges();

            Back();
        }


        private void Back()
        {
            ProductsPage.EditPageOpened = false;
            _frame.Navigate(new ProductsPage(_frame, null));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Back();
        }

    }
}
