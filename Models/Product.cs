
using System;

namespace BeltWarehouse.Models
{
    // класс ремня (товара)
    public class Product : BaseEntity
    {
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public string? Article { get; set; }
        public string? Name { get; set; }
        public string? Material { get; set; }
        public string? Color { get; set; }
        public int Size { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // нормализованное поле для поиска
        public string? Searchable { get; set; }

        // изменение остатка
        public void UpdateQuantity(int amount)
        {
            Quantity += amount;
        }

        // формирование артикула из атрибутов
        public void BuildArticle()
        {
            string categoryPrefix = Category?.Name switch
            {
                "Классические" => "KL",
                "Плетёные" => "PL",
                "Эластичные" => "EL",
                "Дизайнерские" => "DS",
                _ => "XX"
            };

            string materialCode = Material switch
            {
                "Натуральная кожа" => "KO",
                "Замша" => "ZM",
                "Экокожа" => "EK",
                "Текстиль" => "TX",
                "Комбинированный" => "CB",
                _ => "XX"
            };

            string colorCode = Color switch
            {
                "Чёрный" => "BK",
                "Коричневый" => "BR",
                "Бежевый" => "BG",
                "Серый" => "GY",
                "Белый" => "WH",
                _ => "XX"
            };

            Article = $"{categoryPrefix}-{materialCode}-{Size}-{colorCode}";
        }

        // заполнение поискового поля
        public void BuildSearchable()
        {
            string[] parts = { Article ?? "", Name ?? "", Color ?? "", Material ?? "" };
            Searchable = string.Join(" ", parts).ToLowerInvariant();
        }

        // полиморфное описание товара
        public override string GetDescription()
        {
            return $"{Article} | {Name} | {Color} | {Size} см";
        }
    }
}