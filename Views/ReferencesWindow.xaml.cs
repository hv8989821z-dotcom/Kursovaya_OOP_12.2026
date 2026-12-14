using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BeltWarehouse.Data;
using BeltWarehouse.Models;
using BeltWarehouse.Services;

namespace BeltWarehouse.Views
{
    // вспомогательный класс для отображения категории с количеством товаров
    public class CategoryInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProductCount { get; set; }
    }

    // вспомогательный класс для отображения контрагента с количеством операций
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

        // загрузка категорий с количеством товаров
        private void LoadCategories()
        {
            var categories = _referenceService.GetAllCategories();
            var categoryInfo = categories.Select(c => new CategoryInfo
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = _context.Products.Count(p => p.CategoryId == c.Id)
            }).ToList();

            CategoriesGrid.ItemsSource = categoryInfo;
        }

        // загрузка контрагентов с количеством операций
        private void LoadSuppliers()
        {
            var suppliers = _referenceService.GetAllSuppliers();
            var supplierInfo = suppliers.Select(s => new SupplierInfo
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                Role = s.Role,
                OperationCount = _context.Operations.Count(o => o.SupplierId == s.Id)
            }).ToList();

            SuppliersGrid.ItemsSource = supplierInfo;
        }

        // добавление категории
        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            string name = NewCategoryBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название категории.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _referenceService.AddCategory(new Category { Name = name });
            NewCategoryBox.Clear();
            LoadCategories();
        }

        // редактирование категории
        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is CategoryInfo categoryInfo)
            {
                var category = _context.Categories.Find(categoryInfo.Id);
                if (category != null)
                {
                    string newName = Microsoft.VisualBasic.Interaction.InputBox(
                        "Введите новое название:", "Редактировать категорию", category.Name);

                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        category.Name = newName.Trim();
                        _context.SaveChanges();
                        LoadCategories();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите категорию для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // удаление категории
        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is CategoryInfo categoryInfo)
            {
                var products = _context.Products.Where(p => p.CategoryId == categoryInfo.Id).ToList();

                if (products.Count > 0)
                {
                    MessageBox.Show($"Нельзя удалить категорию '{categoryInfo.Name}', так как в ней {products.Count} товаров.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var category = _context.Categories.Find(categoryInfo.Id);
                if (category != null)
                {
                    _context.Categories.Remove(category);
                    _context.SaveChanges();
                    LoadCategories();
                }
            }
            else
            {
                MessageBox.Show("Выберите категорию для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // добавление контрагента
        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            string name = NewSupplierNameBox.Text.Trim();
            string phone = NewSupplierPhoneBox.Text.Trim();
            string role = (NewSupplierRoleCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Заполните название и выберите роль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _referenceService.AddSupplier(new Supplier { Name = name, Phone = phone, Role = role });

            NewSupplierNameBox.Clear();
            NewSupplierPhoneBox.Clear();
            LoadSuppliers();
        }

        // редактирование контрагента
        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (SuppliersGrid.SelectedItem is SupplierInfo supplierInfo)
            {
                var supplier = _context.Suppliers.Find(supplierInfo.Id);
                if (supplier != null)
                {
                    string newName = Microsoft.VisualBasic.Interaction.InputBox(
                        "Введите новое название:", "Редактировать контрагента", supplier.Name);

                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        supplier.Name = newName.Trim();
                        _context.SaveChanges();
                        LoadSuppliers();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите контрагента для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // удаление контрагента
        private void DeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (SuppliersGrid.SelectedItem is SupplierInfo supplierInfo)
            {
                var operations = _context.Operations.Where(o => o.SupplierId == supplierInfo.Id).ToList();

                if (operations.Count > 0)
                {
                    MessageBox.Show($"Нельзя удалить контрагента '{supplierInfo.Name}', так как он используется в {operations.Count} операциях.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var supplier = _context.Suppliers.Find(supplierInfo.Id);
                if (supplier != null)
                {
                    _context.Suppliers.Remove(supplier);
                    _context.SaveChanges();
                    LoadSuppliers();
                }
            }
            else
            {
                MessageBox.Show("Выберите контрагента для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}