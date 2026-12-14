namespace BeltWarehouse.Services
{
    // справочник допустимых значений атрибутов ремня
    public static class AttributeCatalog
    {
        public static readonly string[] Materials =
        {
            "Натуральная кожа", "Замша", "Экокожа", "Текстиль", "Комбинированный"
        };

        public static readonly string[] Colors =
        {
            "Чёрный", "Коричневый", "Бежевый", "Серый", "Белый"
        };

        public static readonly int[] Sizes =
        {
            80, 85, 90, 95, 100, 105, 110, 115, 120, 125, 130
        };
    }
}