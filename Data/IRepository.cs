#nullable enable
using System.Collections.Generic;
using BeltWarehouse.Models;

namespace BeltWarehouse.Data
{
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}