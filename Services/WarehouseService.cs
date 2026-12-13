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

        public WarehouseService(IRepository<Product> productRepo, IRepository<Operation> operationRepo)
        {
            _productRepo = productRepo;
            _operationRepo = operationRepo;
        }

        // проведение операции прихода или расхода
        public void ProcessOperation(Operation op)
        {
            // проверяем, выбран ли товар
            if (op.Product == null)
            {
                throw new Exception("Товар не выбран.");
            }

            // получаем актуальный товар из базы данных
            Product productFromDb = _productRepo.GetById(op.Product.Id);
            if (productFromDb == null)
            {
                throw new Exception("Товар не найден в базе данных.");
            }

            // проверяем тип операции
            if (op.Type == "Приход")
            {
                // увеличиваем остаток
                productFromDb.UpdateQuantity(op.Quantity);
            }
            else if (op.Type == "Расход")
            {
                // проверяем, хватает ли товара на складе
                if (productFromDb.Quantity < op.Quantity)
                {
                    throw new Exception("Недостаточно товара на складе для проведения расхода.");
                }

                // уменьшаем остаток
                productFromDb.UpdateQuantity(-op.Quantity);
            }
            else
            {
                throw new Exception("Неизвестный тип операции.");
            }

            // сохраняем обновленный остаток товара
            _productRepo.Update(productFromDb);

            // сохраняем саму операцию в базу
            _operationRepo.Add(op);
        }
    }
}