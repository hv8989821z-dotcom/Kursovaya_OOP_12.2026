using BeltWarehouse.Data;
using BeltWarehouse.Models;
using BeltWarehouse.Services;
using System.Windows;
using System.Linq;

namespace BeltWarehouse.Views
{
    public partial class ProductWindow : Window
    {
        private AppDbContext _context;
        private ReferenceService _referenceService;
        private Product _product;
        private bool _isNew;

        public ProductWindow(Product product = null)
        {
            InitializeComponent();

            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
                return; // ПОТРОМ УБРАТЬ

            _context = new AppDbContext();

            // создаём репозитории и сервис
            var categoryRepo = new Repository<Category>(_context);
            var supplierRepo = new Repository<Supplier>(_context);
            _referenceService = new ReferenceService(categoryRepo, supplierRepo);

            InitializeComponent();

            _product = product ?? new Product();
            _isNew = (product == null);

            Title = _isNew ? "Добавить ремень" : "Редактировать ремень";
            TitleText.Text = Title;

            LoadCategories();
            FillFields();
        }

        private void LoadCategories()
        {
            var categories = _referenceService.GetAllCategories();
            CategoryCombo.ItemsSource = categories;
            CategoryCombo.DisplayMemberPath = "Name";
            CategoryCombo.SelectedValuePath = "Id";
            // заполнение списков атрибутов
            MaterialCombo.ItemsSource = AttributeCatalog.Materials;
            ColorCombo.ItemsSource = AttributeCatalog.Colors;
            SizeCombo.ItemsSource = AttributeCatalog.Sizes;
        }

        // заполнение полей данными (для редактирования)
        private void FillFields()
        {
            ArticleBox.Text = _product.Article;
            NameBox.Text = _product.Name;
            CategoryCombo.SelectedValue = _product.CategoryId;
            MaterialCombo.SelectedItem = _product.Material;
            ColorCombo.SelectedItem = _product.Color;
            SizeCombo.SelectedItem = _product.Size;
            PriceBox.Text = _product.Price.ToString();
            QuantityBox.Text = _product.Quantity.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // обязательные поля
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                CategoryCombo.SelectedValue == null ||
                MaterialCombo.SelectedItem == null ||
                ColorCombo.SelectedItem == null ||
                SizeCombo.SelectedItem == null ||
                !decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Заполните название, категорию, материал, цвет, размер и корректную цену.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int quantity = 0;
            int.TryParse(QuantityBox.Text, out quantity);

            // находим выбранную категорию объектом (нужно для артикула)
            var category = _referenceService.GetAllCategories()
                .FirstOrDefault(c => c.Id == (int)CategoryCombo.SelectedValue);

            _product.Name = NameBox.Text.Trim();
            _product.CategoryId = category.Id;
            _product.Category = category;
            _product.Material = MaterialCombo.SelectedItem.ToString();
            _product.Color = ColorCombo.SelectedItem.ToString();
            _product.Size = (int)SizeCombo.SelectedItem;
            _product.Price = price;
            _product.Quantity = quantity;

            // автогенерация артикула и поискового поля
            _product.BuildArticle();
            _product.BuildSearchable();

            // проверка уникальности артикула
            string baseArticle = _product.Article;
            int counter = 1;
            while (_context.Products.Any(p => p.Article == _product.Article && p.Id != _product.Id))
            {
                _product.Article = $"{baseArticle}-{counter}";
                counter++;
            }

            if (_isNew)
            {
                _context.Products.Add(_product);
            }
            else
            {
                _context.Products.Update(_product);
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