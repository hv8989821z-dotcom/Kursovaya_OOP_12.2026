using System;
using System.Windows;
using BeltWarehouse.Data;
using BeltWarehouse.Models;
using BeltWarehouse.Services;

namespace BeltWarehouse.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RunDay1Test();
        }

        private void RunDay1Test()
        {
            using (var context = new AppDbContext())
            {
                var productRepo = new Repository<Product>(context);
                var operationRepo = new Repository<Operation>(context);
                var categoryRepo = new Repository<Category>(context);
                var supplierRepo = new Repository<Supplier>(context);

                var service = new WarehouseService(productRepo, operationRepo);

                if (categoryRepo.GetAll().Count == 0)
                {
                    categoryRepo.Add(new Category { Name = "Клиновые" });
                    supplierRepo.Add(new Supplier { Name = "ООО Тест", Phone = "123-45-67", Role = "Поставщик" });
                }

                var category = categoryRepo.GetAll()[0];
                var supplier = supplierRepo.GetAll()[0];

                var testProduct = new Product
                {
                    Article = "ART-001",
                    Name = "Ремень тестовый",
                    Material = "Резина",
                    Color = "Черный",
                    Size = 1000,
                    Price = 500m,
                    Quantity = 10,
                    CategoryId = category.Id,
                    Category = category
                };
                productRepo.Add(testProduct);

                var incomeOp = new Operation
                {
                    ProductId = testProduct.Id,
                    Product = testProduct,
                    SupplierId = supplier.Id,
                    Supplier = supplier,
                    Type = "Приход",
                    Quantity = 5,
                    TotalPrice = 2500m,
                    OperationDate = DateTime.Now
                };
                service.ProcessOperation(incomeOp);

                var expenseOp = new Operation
                {
                    ProductId = testProduct.Id,
                    Product = testProduct,
                    SupplierId = supplier.Id,
                    Supplier = supplier,
                    Type = "Расход",
                    Quantity = 3,
                    TotalPrice = 1500m,
                    OperationDate = DateTime.Now
                };
                service.ProcessOperation(expenseOp);

                var updatedProduct = productRepo.GetById(testProduct.Id);
                string message = $"Тест пройден!\nТекущий остаток ремня '{updatedProduct.Name}': {updatedProduct.Quantity} шт.";

                MessageBox.Show(message);
            }
        }
    }
}