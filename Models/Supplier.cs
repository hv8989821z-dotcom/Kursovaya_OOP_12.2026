namespace BeltWarehouse.Models
{
    // класс контрагента (поставщик или покупатель)
    public class Supplier : BaseEntity
    {
        public required string Name { get; set; }
        public required string Phone { get; set; }
        public required string Role { get; set; }

        // полиморфное описание контрагента
        public override string GetDescription()
        {
            return $"{Name} ({Role})";
        }
    }
}