using System.Linq;
using System.Windows;
using BeltWarehouse.Data;
using BeltWarehouse.Models;
using BeltWarehouse.Services;

namespace BeltWarehouse.Views
{
    // вспомогательный класс для показа категории с числом товаров
    public class CategoryInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProductCount { get; set; }
    }

    // вспомогательный класс для показа контрагента с числом операций
    public class SupplierInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public int OperationCount { get; set; }
    }

    public partial class ReferencesWindow : Window
    {
        private AppDbContext _context;
        private ReferenceService _referenceService;

        public ReferencesWindow()
        {
            InitializeComponent();
            _context = new AppDbContext();

            var categoryRepo = new Repository<Category>(_context);
            var supplierRepo = new Repository<Supplier>(_context);
            _referenceService = new ReferenceService(categoryRepo, supplierRepo);

            LoadCategories();
            LoadSuppliers();
        }

        // загрузка категорий с числом товаров
        private void LoadCategories()
        {
            var categories = _referenceService.GetAllCategories();
            var info = categories.Select(c => new CategoryInfo
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = _context.Products.Count(p => p.CategoryId == c.Id)
            }).ToList();

            CategoriesGrid.ItemsSource = info;
        }

        // загрузка контрагентов с числом операций
        private void LoadSuppliers()
        {
            var suppliers = _referenceService.GetAllSuppliers();
            var info = suppliers.Select(s => new SupplierInfo
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                Role = s.Role,
                OperationCount = _context.Operations.Count(o => o.SupplierId == s.Id)
            }).ToList();

            SuppliersGrid.ItemsSource = info;
        }

        // добавить категорию
        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var window = new CategoryWindow();
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadCategories();
            }
        }

        // редактировать категорию
        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (!(CategoriesGrid.SelectedItem is CategoryInfo info))
            {
                MessageBox.Show("Выберите категорию для редактирования.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var category = _context.Categories.Find(info.Id);
            if (category == null)
            {
                return;
            }

            var window = new CategoryWindow(category);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadCategories();
            }
        }

        // удалить категорию
        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (!(CategoriesGrid.SelectedItem is CategoryInfo info))
            {
                MessageBox.Show("Выберите категорию для удаления.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var products = _context.Products.Where(p => p.CategoryId == info.Id).ToList();
            if (products.Count > 0)
            {
                MessageBox.Show($"Нельзя удалить категорию '{info.Name}', так как в ней {products.Count} товаров.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var category = _context.Categories.Find(info.Id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
                LoadCategories();
            }
        }

        // добавить контрагента
        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            var window = new SupplierWindow();
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadSuppliers();
            }
        }

        // редактировать контрагента
        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (!(SuppliersGrid.SelectedItem is SupplierInfo info))
            {
                MessageBox.Show("Выберите контрагента для редактирования.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var supplier = _context.Suppliers.Find(info.Id);
            if (supplier == null)
            {
                return;
            }

            var window = new SupplierWindow(supplier);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LoadSuppliers();
            }
        }

        // удалить контрагента
        private void DeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (!(SuppliersGrid.SelectedItem is SupplierInfo info))
            {
                MessageBox.Show("Выберите контрагента для удаления.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var operations = _context.Operations.Where(o => o.SupplierId == info.Id).ToList();
            if (operations.Count > 0)
            {
                MessageBox.Show($"Нельзя удалить контрагента '{info.Name}', так как он используется в {operations.Count} операциях.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var supplier = _context.Suppliers.Find(info.Id);
            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                _context.SaveChanges();
                LoadSuppliers();
            }
        }
    }
}