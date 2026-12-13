using System;

namespace BeltWarehouse.Models
{
	// абстрактный базовый класс дл€ всех сущностей
	public abstract class BaseEntity
	{
		public int Id { get; set; }
	}
}