using System.Collections.Generic;
using BeltWarehouse.Data;
using BeltWarehouse.Models;

namespace BeltWarehouse.Services
{
    // сервис для работы со справочниками (категории, поставщики)
    public class ReferenceService
    {
        private readonly IRepository<Category> _categoryRepo;
        private readonly IRepository<Supplier> _supplierRepo;

        public ReferenceService(IRepository<Category> categoryRepo, IRepository<Supplier> supplierRepo)
        {
            _categoryRepo = categoryRepo;
            _supplierRepo = supplierRepo;
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepo.GetAll();
        }

        public List<Supplier> GetAllSuppliers()
        {
            return _supplierRepo.GetAll();
        }

        public void AddCategory(Category category)
        {
            _categoryRepo.Add(category);
        }

        public void AddSupplier(Supplier supplier)
        {
            _supplierRepo.Add(supplier);
        }
    }
}