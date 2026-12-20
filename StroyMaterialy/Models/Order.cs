using System;
using System.Collections.Generic;

namespace StroyMaterialy.Models
{
    /// <summary>Заказ.</summary>
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }

        public int PickupPointId { get; set; }
        public string PickupAddress { get; set; }

        public int ClientId { get; set; }
        public string ClientName { get; set; }

        public string ReceiveCode { get; set; }

        public int StatusId { get; set; }
        public string StatusName { get; set; }

        public List<OrderItem> Items { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
            OrderDate = DateTime.Today;
        }

        /// <summary>Количество позиций в заказе.</summary>
        public int ItemsCount { get { return Items != null ? Items.Count : 0; } }
    }
}
