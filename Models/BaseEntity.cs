using BeltWarehouse.Data;
using BeltWarehouse.Models;
using BeltWarehouse.Views;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace BeltWarehouse.Models
{
    // абстрактный базовый класс для всех сущностей
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        // виртуальный метод для полиморфного описания сущности
        public virtual string GetDescription()
        {
            return $"ID: {Id}";
        }
    }
}


