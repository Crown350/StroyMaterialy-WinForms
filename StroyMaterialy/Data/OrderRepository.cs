using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using StroyMaterialy.Models;

namespace StroyMaterialy.Data
{
    /// <summary>Доступ к данным заказов и их позиций.</summary>
    internal static class OrderRepository
    {
        private const string SelectColumns =
            "SELECT o.id, o.order_date, o.delivery_date, " +
            "o.pickup_point_id, pp.address AS pickup_address, " +
            "o.client_id, cu.full_name AS client_name, " +
            "o.receive_code, o.status_id, st.name AS status_name " +
            "FROM customer_order o " +
            "JOIN pickup_point pp ON pp.id = o.pickup_point_id " +
            "JOIN app_user cu ON cu.id = o.client_id " +
            "JOIN order_status st ON st.id = o.status_id ";

        /// <summary>Возвращает список заказов с количеством позиций (поиск по тексту).</summary>
        public static List<Order> GetOrders(string search = null)
        {
            var list = new List<Order>();
            string sql = SelectColumns;

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                if (!string.IsNullOrWhiteSpace(search))
                {
                    sql += "WHERE (cu.full_name LIKE @s OR st.name LIKE @s " +
                           "OR pp.address LIKE @s OR o.receive_code LIKE @s) ";
                    command.Parameters.AddWithValue("@s", "%" + search.Trim() + "%");
                }
                sql += "ORDER BY o.id";
                command.CommandText = sql;

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(Map(reader));
                }
            }

            // Загружаем позиции для каждого заказа.
            foreach (var order in list)
                order.Items = GetItems(order.Id);

            return list;
        }

        public static Order GetById(int id)
        {
            Order order = null;
            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(SelectColumns + "WHERE o.id = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        order = Map(reader);
                }
            }

            if (order != null)
                order.Items = GetItems(order.Id);

            return order;
        }

        public static List<OrderItem> GetItems(int orderId)
        {
            var items = new List<OrderItem>();
            const string sql =
                "SELECT oi.id, oi.order_id, oi.product_article, p.name AS product_name, oi.quantity " +
                "FROM order_item oi " +
                "JOIN product p ON p.article = oi.product_article " +
                "WHERE oi.order_id = @id ORDER BY oi.id";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", orderId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new OrderItem
                        {
                            Id = reader.GetInt32("id"),
                            OrderId = reader.GetInt32("order_id"),
                            ProductArticle = reader.GetString("product_article"),
                            ProductName = reader.GetString("product_name"),
                            Quantity = reader.GetInt32("quantity")
                        });
                    }
                }
            }

            return items;
        }

        /// <summary>Добавляет заказ вместе с позициями в одной транзакции.</summary>
        public static int Insert(Order order)
        {
            using (var connection = Database.GetConnection())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    const string sql =
                        "INSERT INTO customer_order (order_date, delivery_date, pickup_point_id, " +
                        "client_id, receive_code, status_id) " +
                        "VALUES (@order_date, @delivery_date, @pickup, @client, @code, @status); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS int);";

                    int newId;
                    using (var command = new SqlCommand(sql, connection, transaction))
                    {
                        FillOrderParameters(command, order);
                        newId = (int)command.ExecuteScalar();
                    }

                    SaveItems(connection, transaction, newId, order.Items);
                    transaction.Commit();
                    return newId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Обновляет заказ и пересоздаёт его позиции в одной транзакции.</summary>
        public static void Update(Order order)
        {
            using (var connection = Database.GetConnection())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    const string sql =
                        "UPDATE customer_order SET order_date = @order_date, " +
                        "delivery_date = @delivery_date, pickup_point_id = @pickup, " +
                        "client_id = @client, receive_code = @code, status_id = @status " +
                        "WHERE id = @id";

                    using (var command = new SqlCommand(sql, connection, transaction))
                    {
                        FillOrderParameters(command, order);
                        command.Parameters.AddWithValue("@id", order.Id);
                        command.ExecuteNonQuery();
                    }

                    using (var del = new SqlCommand(
                        "DELETE FROM order_item WHERE order_id = @id", connection, transaction))
                    {
                        del.Parameters.AddWithValue("@id", order.Id);
                        del.ExecuteNonQuery();
                    }

                    SaveItems(connection, transaction, order.Id, order.Items);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public static void Delete(int id)
        {
            // Позиции удаляются каскадно (ON DELETE CASCADE).
            const string sql = "DELETE FROM customer_order WHERE id = @id";
            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        private static void SaveItems(
            SqlConnection connection, SqlTransaction transaction, int orderId, List<OrderItem> items)
        {
            if (items == null)
                return;

            const string sql =
                "INSERT INTO order_item (order_id, product_article, quantity) " +
                "VALUES (@order, @article, @quantity)";

            foreach (var item in items)
            {
                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@order", orderId);
                    command.Parameters.AddWithValue("@article", item.ProductArticle);
                    command.Parameters.AddWithValue("@quantity", item.Quantity);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void FillOrderParameters(SqlCommand command, Order order)
        {
            command.Parameters.AddWithValue("@order_date", order.OrderDate);
            command.Parameters.AddWithValue("@delivery_date",
                order.DeliveryDate.HasValue ? (object)order.DeliveryDate.Value : DBNull.Value);
            command.Parameters.AddWithValue("@pickup", order.PickupPointId);
            command.Parameters.AddWithValue("@client", order.ClientId);
            command.Parameters.AddWithValue("@code",
                string.IsNullOrEmpty(order.ReceiveCode) ? (object)DBNull.Value : order.ReceiveCode);
            command.Parameters.AddWithValue("@status", order.StatusId);
        }

        private static Order Map(SqlDataReader reader)
        {
            return new Order
            {
                Id = reader.GetInt32("id"),
                OrderDate = reader.GetDateTime("order_date"),
                DeliveryDate = reader["delivery_date"] == DBNull.Value
                    ? (DateTime?)null : reader.GetDateTime("delivery_date"),
                PickupPointId = reader.GetInt32("pickup_point_id"),
                PickupAddress = reader.GetString("pickup_address"),
                ClientId = reader.GetInt32("client_id"),
                ClientName = reader.GetString("client_name"),
                ReceiveCode = reader["receive_code"] == DBNull.Value ? null : reader.GetString("receive_code"),
                StatusId = reader.GetInt32("status_id"),
                StatusName = reader.GetString("status_name")
            };
        }
    }
}
