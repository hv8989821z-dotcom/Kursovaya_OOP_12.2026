using BeltWarehouse.Data;
using BeltWarehouse.Models;
using BeltWarehouse.Views;
using System;
using System.Linq;
using System.Windows;

namespace BeltWarehouse
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();
                SeedData(context);
            }

            var mainWindow = new MainWindow();
            mainWindow.Show();
        }


        // начальное заполнение базы тестовыми данными
        private void SeedData(AppDbContext context)
        {
            if (context.Categories.Any())
            {
                System.Diagnostics.Debug.WriteLine("SeedData пропущен: категории уже есть");
                return;
            }

            System.Diagnostics.Debug.WriteLine("SeedData: начинаю наполнение...");

            // категории брючных ремней
            var cat1 = new Category { Name = "Классические" };
            var cat2 = new Category { Name = "Плетёные" };
            var cat3 = new Category { Name = "Эластичные" };
            var cat4 = new Category { Name = "Дизайнерские" };
            context.Categories.AddRange(cat1, cat2, cat3, cat4);

            // контрагенты
            var supplier1 = new Supplier { Name = "ООО КожаМастер", Phone = "8-800-555-35-35", Role = "Поставщик" };
            var supplier2 = new Supplier { Name = "ИП Петров", Phone = "8-900-111-22-33", Role = "Поставщик" };
            var buyer1 = new Supplier { Name = "Магазин Стиль", Phone = "8-495-123-45-67", Role = "Покупатель" };
            var buyer2 = new Supplier { Name = "Бутик Модерн", Phone = "8-812-987-65-43", Role = "Покупатель" };
            context.Suppliers.AddRange(supplier1, supplier2, buyer1, buyer2);

            context.SaveChanges();
            System.Diagnostics.Debug.WriteLine($"SeedData: добавлено товаров {context.Products.Count()}");

            // товары 
            var products = new[]
            {
        new Product { Name = "Классический кожаный ремень", 
            Material = "Натуральная кожа", Color = "Чёрный", 
            Size = 105, 
            Price = 2500m, 
            Quantity = 15, 
            CategoryId = cat1.Id },

        new Product { Name = "Укороченный классический кожаный ремень",
            Material = "Натуральная кожа", Color = "Чёрный",
            Size = 95,
            Price = 2500m,
            Quantity = 15,
            CategoryId = cat1.Id },

        new Product { Name = "Классический кожаный ремень",
            Material = "Натуральная кожа", Color = "Чёрный",
            Size = 95,
            Price = 2500m,
            Quantity = 15,
            CategoryId = cat1.Id },

        new Product { Name = "Классический кожаный ремень", 
            Material = "Натуральная кожа", 
            Color = "Коричневый", 
            Size = 100, 
            Price = 2700m, 
            Quantity = 12, 
            CategoryId = cat1.Id },

        new Product { Name = "Плетёный текстильный ремень", 
            Material = "Текстиль", 
            Color = "Чёрный", 
            Size = 105, 
            Price = 1200m, 
            Quantity = 25, 
            CategoryId = cat2.Id },

        new Product { Name = "Плетёный текстильный ремень", 
            Material = "Текстиль", 
            Color = "Бежевый", 
            Size = 95, Price = 1100m,
            Quantity = 18,
            CategoryId = cat2.Id },

        new Product { Name = "Эластичный спортивный ремень", 
            Material = "Комбинированный", 
            Color = "Чёрный", 
            Size = 90, 
            Price = 800m, 
            Quantity = 30, 
            CategoryId = cat3.Id },

        new Product { Name = "Эластичный спортивный ремень",
            Material = "Комбинированный", 
            Color = "Серый", 
            Size = 100, 
            Price = 850m, 
            Quantity = 22,
            CategoryId = cat3.Id },

        new Product { Name = "Дизайнерский ремень из замши", 
            Material = "Замша", 
            Color = "Коричневый", 
            Size = 95, 
            Price = 4500m, 
            Quantity = 5, 
            CategoryId = cat4.Id },

        new Product { Name = "Дизайнерский ремень из замши", 
            Material = "Замша", 
            Color = "Чёрный", 
            Size = 100, 
            Price = 4800m, 
            Quantity = 4, 
            CategoryId = cat4.Id },

        new Product { Name = "Классический ремень из экокожи", 
            Material = "Экокожа", 
            Color = "Чёрный", 
            Size = 110, 
            Price = 1500m, 
            Quantity = 20, 
            CategoryId = cat1.Id },

        new Product { Name = "Классический ремень из экокожи", 
            Material = "Экокожа", 
            Color = "Белый", 
            Size = 95, 
            Price = 1600m, 
            Quantity = 10, 
            CategoryId = cat1.Id }
    };

            // маппинг категории по id для корректного артикула
            var categoryById = new System.Collections.Generic.Dictionary<int, Category> {
            { cat1.Id, cat1 }, { cat2.Id, cat2 }, { cat3.Id, cat3 }, { cat4.Id, cat4 } };

            foreach (var p in products)
            {
                p.Category = categoryById[p.CategoryId];
                p.BuildArticle();
                p.BuildSearchable();
            }

            context.Products.AddRange(products);
            context.SaveChanges();
        }


    }
}