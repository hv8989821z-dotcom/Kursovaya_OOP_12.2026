using System;

namespace BeltWarehouse.Models
{
    // класс операции прихода или расхода
    public class Operation : BaseEntity
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public string? Type { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OperationDate { get; set; }

        // полиморфное описание операции
        public override string GetDescription()
        {
            return $"{Type}: {Quantity} шт. на сумму {TotalPrice} руб.";
        }
    }
}