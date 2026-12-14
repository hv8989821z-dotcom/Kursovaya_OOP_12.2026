using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using BeltWarehouse.Data;
using BeltWarehouse.Models;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace BeltWarehouse.Views
{
    public partial class LowStockWindow : Window
    {
        private AppDbContext _context;

        public LowStockWindow()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadLowStock();
        }

        private void LoadLowStock()
        {
            var lowStock = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Quantity < 5)
                .OrderBy(p => p.Quantity)
                .ToList();

            LowStockGrid.ItemsSource = lowStock;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // экспорт мини-отчёта по критическому остатку
        private void ExportReport_Click(object sender, RoutedEventArgs e)
        {
            var items = LowStockGrid.ItemsSource as System.Collections.Generic.List<Product>;

            if (items == null || items.Count == 0)
            {
                MessageBox.Show("Нет товаров с критическим остатком для формирования отчёта.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var sb = new StringBuilder();

            // Шапка отчёта
            sb.AppendLine($"ОТЧЁТ: КРИТИЧЕСКИЙ ОСТАТОК;{DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine("Порог;менее 5 шт.");
            sb.AppendLine();

            // Заголовки столбцов таблицы
            sb.AppendLine("Артикул;Название;Категория;Материал;Цвет;Размер;Остаток (шт.);Цена (руб.);Сумма (руб.)");

            int totalPieces = 0;
            decimal totalValue = 0;

            foreach (var p in items)
            {
                decimal rowSum = p.Price * p.Quantity;
                totalPieces += p.Quantity;
                totalValue += rowSum;

                sb.AppendLine(string.Join(";",
                    EscapeCsv(p.Article),
                    EscapeCsv(p.Name),
                    EscapeCsv(p.Category?.Name ?? "—"),
                    EscapeCsv(p.Material),
                    EscapeCsv(p.Color),
                    p.Size,
                    p.Quantity,
                    p.Price.ToString("0.00"),
                    rowSum.ToString("0.00")
                ));
            }

            sb.AppendLine();
            sb.AppendLine($"Всего позиций;{items.Count}");
            sb.AppendLine($"Всего штук;{totalPieces}");
            sb.AppendLine($"Общая стоимость остатка;{totalValue:0.00}");

            var dialog = new SaveFileDialog
            {
                Filter = "CSV (разделители - точки с запятой) (*.csv)|*.csv",
                FileName = $"otchet_kriticheskiy_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (dialog.ShowDialog() == true)
            {
                // true в UTF8Encoding добавляет BOM, без которого Excel ломает кириллицу
                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Отчёт сохранён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // Вспомогательный метод на случай, если в названии попадётся ; или кавычки
            static string EscapeCsv(string? value)
            {
                if (string.IsNullOrEmpty(value)) return "";
                if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
                    return $"\"{value.Replace("\"", "\"\"")}\"";
                return value;
            }

        }
    }
}