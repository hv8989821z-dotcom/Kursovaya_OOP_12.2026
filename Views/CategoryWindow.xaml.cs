using System.Linq;
using System.Windows;
using BeltWarehouse.Data;
using BeltWarehouse.Models;

namespace BeltWarehouse.Views
{
    public partial class CategoryWindow : Window
    {
        private AppDbContext _context;
        private Category _category;
        private bool _isNew;

        public CategoryWindow(Category category = null)
        {
            InitializeComponent();
            _context = new AppDbContext();
            _category = category ?? new Category { Name = "" };
            _isNew = (category == null);

            Title = _isNew ? "Добавить категорию" : "Редактировать категорию";
            TitleText.Text = Title;
            CategoryNameBox.Text = _category.Name;

            // показываем количество товаров (только для чтения)
            if (_isNew)
            {
                ProductCountBox.Text = "0";
            }
            else
            {
                int count = _context.Products.Count(p => p.CategoryId == _category.Id);
                ProductCountBox.Text = count.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = CategoryNameBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название категории.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool duplicate = _context.Categories.Any(c => c.Name == name && c.Id != _category.Id);
            if (duplicate)
            {
                MessageBox.Show("Категория с таким названием уже существует.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _category.Name = name;

            if (_isNew)
            {
                _context.Categories.Add(_category);
            }
            else
            {
                _context.Categories.Update(_category);
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}