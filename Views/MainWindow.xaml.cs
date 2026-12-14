using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using BeltWarehouse.Data;
using BeltWarehouse.Models;

namespace BeltWarehouse.Views
{
    public partial class MainWindow : Window
    {
        private AppDbContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadProducts();
        }

        // загрузка списка товаров с категорией
        private void LoadProducts()
        {
            var products = _context.Products.Include(p => p.Category).ToList();
            ProductsGrid.ItemsSource = products;
            UpdateStats(products);
        }

        // подсчёт итоговой строки
        private void UpdateStats(List<Product> products)
        {
            int positions = products.Count;
            int totalPieces = products.Sum(p => p.Quantity);
            decimal totalValue = products.Sum(p => p.Price * p.Quantity);
            TotalCountText.Text = $"{positions} поз., {totalPieces} шт.";
            TotalValueText.Text = $"{totalValue:N0} руб.";
        }

        // фильтрация таблицы при вводе текста
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.ToLowerInvariant().Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadProducts();
                return;
            }

            var filtered = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Searchable != null && p.Searchable.Contains(searchText))
                .ToList();

            ProductsGrid.ItemsSource = filtered;
            UpdateStats(filtered);
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductWindow();
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product product)
            {
                var window = new ProductWindow(product);
                window.Owner = this;

                if (window.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product product)
            {
                var operations = _context.Operations.Where(o => o.ProductId == product.Id).ToList();

                if (operations.Count > 0)
                {
                    MessageBox.Show($"Нельзя удалить товар '{product.Name}', так как он используется в {operations.Count} операциях.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить товар '{product.Name}'?", "Подтверждение",
                                             MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Products.Remove(product);
                    _context.SaveChanges();
                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void IncomeButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OperationWindow("Приход");
            window.Owner = this;
            window.ShowDialog();
            LoadProducts();
        }

        private void ExpenseButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OperationWindow("Расход");
            window.Owner = this;
            window.ShowDialog();
            LoadProducts();
        }

        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OperationWindow();
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void ReferencesButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new ReferencesWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void LowStockButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new LowStockWindow();
            window.Owner = this;
            window.ShowDialog();
        }


    }
}