using BeltWarehouse.Data;
using BeltWarehouse.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace BeltWarehouse.Views
{
    public partial class MainWindow : Window
    {
        private readonly Repository<Product> _productRepo;
        private readonly Repository<Operation> _operationRepo;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;

            var context = new AppDbContext();
            _productRepo = new Repository<Product>(context);
            _operationRepo = new Repository<Operation>(context);
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = _productRepo.GetAllIncluding(p => p.Category);
            ProductsGrid.ItemsSource = products;
            UpdateStats(products);
        }

        private void UpdateStats(List<Product> products)
        {
            int positions = products.Count;
            int totalPieces = products.Sum(p => p.Quantity);
            decimal totalValue = products.Sum(p => p.Price * p.Quantity);
            TotalCountText.Text = $"{positions} поз., {totalPieces} шт.";
            TotalValueText.Text = $"{totalValue:N0} руб.";
        }

        //Для принудительного обновления гл экрана
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            // Сначала обновляем данные
            LoadProducts();

            // Анимация легкого мигания самой таблицы (прозрачность от 0.3 до 1.0)
            var blinkAnimation = new DoubleAnimation
            {
                From = 0.3,
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(450),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            ProductsGrid.BeginAnimation(UIElement.OpacityProperty, blinkAnimation);
        }

        // двойной клик по строке открывает историю товара
        private void ProductsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product product)
            {
                var window = new HistoryWindow(product);
                window.Owner = this;
                window.ShowDialog();
            }
        }
        //для просмотра истории движения товара
        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product product)
            {
                var window = new HistoryWindow(product);
                window.Owner = this;
                window.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите товар.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.ToLowerInvariant().Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadProducts();
                return;
            }

            var filtered = _productRepo.GetAllIncluding(p => p.Category)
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

        // 
        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product product)
            {
                var operations = _operationRepo.GetAll().Where(o => o.ProductId == product.Id).ToList();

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
                    _productRepo.Delete(product.Id); // 
                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        //  добавлена проверка == true чтобы не обновлять таблицу при отмене
        private void IncomeButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OperationWindow("Приход");
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        //добавлена проверка == true
        private void ExpenseButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new OperationWindow("Расход");
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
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