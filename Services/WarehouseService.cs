using System;
using BeltWarehouse.Data;
using BeltWarehouse.Models;

namespace BeltWarehouse.Services
{
    // класс бизнес-логики склада
    public class WarehouseService
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Operation> _operationRepo;
        private readonly AppDbContext _context;

        public WarehouseService(IRepository<Product> productRepo,
                                IRepository<Operation> operationRepo,
                                AppDbContext context)
        {
            _productRepo = productRepo;
            _operationRepo = operationRepo;
            _context = context;
        }

        // проведение операции прихода или расхода
        public void ProcessOperation(Operation op)
        {
            // провер€ем, выбран ли товар
            if (op.ProductId == 0)
            {
                throw new Exception("“овар не выбран.");
            }

            // получаем актуальный товар из базы данных (с трекингом)
            Product productFromDb = _context.Products.Find(op.ProductId);
            if (productFromDb == null)
            {
                throw new Exception("“овар не найден в базе данных.");
            }

            // получаем поставщика
            Supplier supplierFromDb = _context.Suppliers.Find(op.SupplierId);
            if (supplierFromDb == null)
            {
                throw new Exception(" онтрагент не найден.");
            }

            // провер€ем тип операции
            if (op.Type == "ѕриход")
            {
                // увеличиваем остаток
                productFromDb.Quantity += op.Quantity;

                // обновл€ем цену товара при новой закупке
                decimal unitPrice = op.TotalPrice / op.Quantity;
                productFromDb.Price = unitPrice;
            }
            else if (op.Type == "–асход")
            {
                // провер€ем, хватает ли товара на складе
                if (productFromDb.Quantity < op.Quantity)
                {
                    throw new Exception("Ќедостаточно товара на складе дл€ проведени€ расхода.");
                }

                // уменьшаем остаток
                productFromDb.Quantity -= op.Quantity;
            }
            else
            {
                throw new Exception("Ќеизвестный тип операции.");
            }

            // сохран€ем обновлЄнный остаток товара
            _context.SaveChanges();

            // создаЄм операцию только с Id, без св€занных объектов
            var operation = new Operation
            {
                ProductId = productFromDb.Id,
                SupplierId = supplierFromDb.Id,
                Type = op.Type,
                Quantity = op.Quantity,
                TotalPrice = op.TotalPrice,
                OperationDate = DateTime.Now
            };

            // сохран€ем саму операцию в базу
            _operationRepo.Add(operation);
        }
    }
}