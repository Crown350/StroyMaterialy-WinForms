using System.Collections.Generic;
using System.Data.SqlClient;
using StroyMaterialy.Models;

namespace StroyMaterialy.Data
{
    /// <summary>Доступ к справочникам (категории, производители и т.д.).</summary>
    internal static class ReferenceRepository
    {
        private static List<Reference> LoadReference(string table)
        {
            var list = new List<Reference>();
            string sql = "SELECT id, name FROM " + table + " ORDER BY name";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Reference(reader.GetInt32("id"), reader.GetString("name")));
                }
            }

            return list;
        }

        public static List<Reference> GetCategories()
        {
            return LoadReference("category");
        }

        public static List<Reference> GetManufacturers()
        {
            return LoadReference("manufacturer");
        }

        public static List<Reference> GetSuppliers()
        {
            return LoadReference("supplier");
        }

        public static List<Reference> GetUnits()
        {
            return LoadReference("unit");
        }

        public static List<Reference> GetOrderStatuses()
        {
            return LoadReference("order_status");
        }

        public static List<PickupPoint> GetPickupPoints()
        {
            var list = new List<PickupPoint>();
            const string sql = "SELECT id, address FROM pickup_point ORDER BY id";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new PickupPoint
                    {
                        Id = reader.GetInt32("id"),
                        Address = reader.GetString("address")
                    });
                }
            }

            return list;
        }

        /// <summary>Возвращает клиентов (для выбора в заказе).</summary>
        public static List<Reference> GetClients()
        {
            var list = new List<Reference>();
            const string sql =
                "SELECT id, full_name FROM app_user WHERE role_id = 3 ORDER BY full_name";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Reference(reader.GetInt32("id"), reader.GetString("full_name")));
                }
            }

            return list;
        }
    }
}
