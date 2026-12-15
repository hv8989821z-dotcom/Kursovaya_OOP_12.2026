using System.Windows;
using System.Windows.Controls;
using BeltWarehouse.Data;
using BeltWarehouse.Models;

namespace BeltWarehouse.Views
{
    public partial class SupplierWindow : Window
    {
        private AppDbContext _context;
        private Supplier _supplier;
        private bool _isNew;

        public SupplierWindow(Supplier supplier = null)
        {
            InitializeComponent();
            _context = new AppDbContext();
            _supplier = supplier ?? new Supplier { Name = "", Phone = "", Role = "" };
            _isNew = (supplier == null);

            Title = _isNew ? "Добавить контрагента" : "Редактировать контрагента";
            TitleText.Text = Title;

            NameBox.Text = _supplier.Name;
            PhoneBox.Text = _supplier.Phone;

            // выбираем роль в ComboBox
            if (!string.IsNullOrEmpty(_supplier.Role))
            {
                foreach (ComboBoxItem item in RoleCombo.Items)
                {
                    if (item.Content?.ToString() == _supplier.Role)
                    {
                        RoleCombo.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string role = (RoleCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Заполните название и выберите роль.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _supplier.Name = name;
            _supplier.Phone = PhoneBox.Text.Trim();
            _supplier.Role = role;

            if (_isNew)
            {
                _context.Suppliers.Add(_supplier);
            }
            else
            {
                _context.Suppliers.Update(_supplier);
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