namespace StroyMaterialy.Models
{
    /// <summary>Позиция заказа (товар и его количество в заказе).</summary>
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string ProductArticle { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
    }
}
