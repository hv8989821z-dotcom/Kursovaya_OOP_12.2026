using BeltWarehouse.Data;
using BeltWarehouse.Models;
using BeltWarehouse.Services;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BeltWarehouse.Views
{
    public partial class OperationWindow : Window
    {
        private AppDbContext _context;
        private ReferenceService _referenceService;
        private WarehouseService _warehouseService;
        private Operation _lastOperation;
        private bool _operationCompleted;

        private Repository<Product> _productRepo;
        private Repository<Supplier> _supplierRepo;

        // единый конструктор с опциональным типом операции
        public OperationWindow(string operationType = null)
        {
            InitializeComponent();
            _context = new AppDbContext();

            var categoryRepo = new Repository<Category>(_context);
            var supplierRepo = new Repository<Supplier>(_context);
            var productRepo = new Repository<Product>(_context);
            var operationRepo = new Repository<Operation>(_context);

            _referenceService = new ReferenceService(categoryRepo, supplierRepo);
            _warehouseService = new WarehouseService(productRepo, operationRepo, _context); // передаём контекст
            _supplierRepo = supplierRepo;

            LoadProducts();
            LoadSuppliers();

            if (operationType != null)
            {
                TypeCombo.SelectedItem = TypeCombo.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content?.ToString() == operationType);
            }

            UpdateSupplierFilter();
        }


        // разрешает только цифры и разделитель
        private void NumberBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c) && c != ',' && c != '.')
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        // выделяет ноль при клике
        private void NumberBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.TextBox tb)
            {
                string t = tb.Text.Trim();
                if (t == "0" || t == "0,00" || t == "0.00")
                {
                    tb.SelectAll();
                }
            }
        }

        // загрузка товаров в ComboBox
        private void LoadProducts()
        {
            var products = _context.Products.ToList();
            ProductCombo.ItemsSource = products;
            ProductCombo.DisplayMemberPath = "Name";
            ProductCombo.SelectedValuePath = "Id";
        }

        // загрузка контрагентов
        private void LoadSuppliers()
        {
            var suppliers = _referenceService.GetAllSuppliers();
            SupplierCombo.ItemsSource = suppliers;
            SupplierCombo.DisplayMemberPath = "Name";
            SupplierCombo.SelectedValuePath = "Id";
        }

        // фильтр контрагентов по типу операции
        private void UpdateSupplierFilter()
        {
            // защита от срабатывания до инициализации сервисов
            if (_referenceService == null || SupplierCombo == null)
            {
                return;
            }

            var selectedType = (TypeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
            var suppliers = _referenceService.GetAllSuppliers();

            if (selectedType == "Приход")
            {
                suppliers = suppliers.Where(s => s.Role == "Поставщик").ToList();
            }
            else if (selectedType == "Расход")
            {
                suppliers = suppliers.Where(s => s.Role == "Покупатель").ToList();
            }

            SupplierCombo.ItemsSource = suppliers;
            SupplierCombo.SelectedIndex = -1;
        }

        // при смене типа операции обновляем список контрагентов
        private void TypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSupplierFilter();
        }


        // при выборе товара подтягиваем цену и остаток
        private void ProductCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductCombo.SelectedItem is Product product)
            {
                CurrentQuantityBox.Text = product.Quantity.ToString();
                PriceBox.Text = product.Price.ToString();
                RecalculateTotal();
            }
            else
            {
                CurrentQuantityBox.Text = "";
                PriceBox.Text = "";
                TotalPriceBox.Text = "";
            }
        }

        // при изменении количества пересчитываем сумму
        private void QuantityBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RecalculateTotal();
        }

        // пересчёт суммы с учётом введённой цены
        private void RecalculateTotal()
        {
            if (ProductCombo.SelectedItem is Product &&
                int.TryParse(QuantityBox.Text, out int quantity) &&
                decimal.TryParse(PriceBox.Text, out decimal price))
            {
                TotalPriceBox.Text = (price * quantity).ToString();
            }
            else
            {
                TotalPriceBox.Text = "";
            }
        }

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductCombo.SelectedItem == null ||
                SupplierCombo.SelectedItem == null ||
                string.IsNullOrWhiteSpace(QuantityBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text, out decimal unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Введите корректную цену.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var product = ProductCombo.SelectedItem as Product;
            var supplier = SupplierCombo.SelectedItem as Supplier;
            var type = (TypeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();

            if (product == null || supplier == null || string.IsNullOrEmpty(type))
            {
                MessageBox.Show("Пожалуйста, выберите товар, контрагента и тип операции.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (type == "Расход" && product.Quantity < quantity)
            {
                MessageBox.Show($"Недостаточно товара на складе. Доступно: {product.Quantity} шт.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var operation = new Operation
            {
                ProductId = product.Id,
                SupplierId = supplier.Id,
                Type = type,
                Quantity = quantity,
                TotalPrice = unitPrice * quantity,
                OperationDate = DateTime.Now
            };

            try
            {
                _warehouseService.ProcessOperation(operation);
                _lastOperation = operation;
                _operationCompleted = true;

                // блокируем кнопку, чтобы не провести дубль
                ProcessButton.IsEnabled = false;

                MessageBox.Show($"Операция '{type}' проведена успешно.\nСумма: {operation.TotalPrice} руб.\n\nТеперь можно сохранить квитанцию или закрыть окно.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при проведении операции: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // формирование текста квитанции
        private string BuildReceipt()
        {
            if (_lastOperation == null)
            {
                return "";
            }

            // получаем товар и контрагента напрямую из контекста
            var product = _context.Products.Find(_lastOperation.ProductId);
            var supplier = _context.Suppliers.Find(_lastOperation.SupplierId);

            if (product == null || supplier == null)
            {
                return "Ошибка: данные операции не найдены в базе.";
            }

            var sb = new StringBuilder();
            sb.AppendLine("         КВИТАНЦИЯ         ");
            sb.AppendLine($"Дата: {_lastOperation.OperationDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Тип: {_lastOperation.Type}");
            sb.AppendLine();
            sb.AppendLine("Товар: " + product.GetDescription());
            sb.AppendLine("Контрагент: " + supplier.GetDescription());
            sb.AppendLine();
            sb.AppendLine("Количество: " + _lastOperation.Quantity + " шт.");
            sb.AppendLine("Цена за шт.: " + product.Price + " руб.");
            sb.AppendLine("ИТОГО: " + _lastOperation.TotalPrice + " руб.");
            return sb.ToString();
        }

        // сохранение квитанции в txt
        private void ReceiptButton_Click(object sender, RoutedEventArgs e)
        {
            if (_lastOperation == null)
            {
                MessageBox.Show("Сначала проведите операцию.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new SaveFileDialog();
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt";
            dialog.FileName = $"kvitantsiya_{_lastOperation.Id}.txt";

            if (dialog.ShowDialog() == true)
            {
                File.WriteAllText(dialog.FileName, BuildReceipt());
                MessageBox.Show("Квитанция сохранена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // если операция проведена - ставим true, чтобы таблица обновилась
            DialogResult = _operationCompleted;
            Close();
        }


    }
}