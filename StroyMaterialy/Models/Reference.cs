namespace StroyMaterialy.Models
{
    /// <summary>Простой справочник «Идентификатор — Наименование».</summary>
    public class Reference
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Reference()
        {
        }

        public Reference(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Используется для отображения в выпадающих списках (ComboBox).
        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>Пункт выдачи заказа.</summary>
    public class PickupPoint
    {
        public int Id { get; set; }
        public string Address { get; set; }

        public override string ToString()
        {
            return Address;
        }
    }
}
