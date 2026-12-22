using BeltWarehouse.Data;
using BeltWarehouse.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;

namespace BeltWarehouse.Views
{
    public partial class HistoryWindow : Window
    {
        public HistoryWindow(Product product)
        {
            InitializeComponent();

            using var context = new AppDbContext();

            // операции по выбранному товару с подгрузкой контрагента
            var ops = context.Operations
                .Include(o => o.Supplier)
                .Where(o => o.ProductId == product.Id)
                .OrderByDescending(o => o.OperationDate)
                .ToList();

            TitleText.Text = $"История: {product.Name} ({product.Article})";
            HistoryGrid.ItemsSource = ops;

            int income = ops.Where(o => o.Type == "Приход").Sum(o => o.Quantity);
            int expense = ops.Where(o => o.Type == "Расход").Sum(o => o.Quantity);
            SummaryText.Text = $"Приход: {income} шт., Расход: {expense} шт.";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}