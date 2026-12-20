namespace StroyMaterialy.Models
{
    /// <summary>Товар.</summary>
    public class Product
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }

        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        public int UnitId { get; set; }
        public string UnitName { get; set; }

        public decimal Price { get; set; }
        public int Discount { get; set; }
        public int StockQuantity { get; set; }
        public string Photo { get; set; }

        /// <summary>Итоговая цена с учётом действующей скидки.</summary>
        public decimal FinalPrice
        {
            get { return decimal.Round(Price * (100 - Discount) / 100m, 2); }
        }

        /// <summary>Товар продаётся со скидкой.</summary>
        public bool HasDiscount { get { return Discount > 0; } }

        /// <summary>Товара нет на складе.</summary>
        public bool IsOutOfStock { get { return StockQuantity <= 0; } }
    }
}
