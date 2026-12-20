using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using StroyMaterialy.Models;

namespace StroyMaterialy.Data
{
    /// <summary>Параметры сортировки списка товаров.</summary>
    public enum ProductSortField
    {
        None = 0,
        StockQuantity = 1,
        Price = 2,
        Discount = 3
    }

    /// <summary>Доступ к данным товаров: выборка, фильтрация, сортировка и CRUD.</summary>
    internal static class ProductRepository
    {
        private const string SelectColumns =
            "SELECT p.article, p.name, p.description, " +
            "p.category_id, c.name AS category_name, " +
            "p.manufacturer_id, m.name AS manufacturer_name, " +
            "p.supplier_id, s.name AS supplier_name, " +
            "p.unit_id, u.name AS unit_name, " +
            "p.price, p.discount, p.stock_quantity, p.photo " +
            "FROM product p " +
            "JOIN category c ON c.id = p.category_id " +
            "JOIN manufacturer m ON m.id = p.manufacturer_id " +
            "JOIN supplier s ON s.id = p.supplier_id " +
            "JOIN unit u ON u.id = p.unit_id ";

        /// <summary>
        /// Возвращает список товаров с учётом поиска, фильтра по производителю и сортировки.
        /// Поиск ведётся по всем текстовым полям. Фильтр и поиск применяются совместно.
        /// </summary>
        public static List<Product> GetProducts(
            string search = null,
            int? manufacturerId = null,
            ProductSortField sortField = ProductSortField.None,
            bool ascending = true)
        {
            var list = new List<Product>();
            var conditions = new List<string>();
            string sql = SelectColumns;

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (!string.IsNullOrWhiteSpace(search))
                {
                    // Поиск по всем текстовым атрибутам одновременно.
                    conditions.Add(
                        "(p.article LIKE @s OR p.name LIKE @s OR p.description LIKE @s " +
                        "OR c.name LIKE @s OR m.name LIKE @s OR s.name LIKE @s OR u.name LIKE @s)");
                    command.Parameters.AddWithValue("@s", "%" + search.Trim() + "%");
                }

                if (manufacturerId.HasValue)
                {
                    conditions.Add("p.manufacturer_id = @manufacturer");
                    command.Parameters.AddWithValue("@manufacturer", manufacturerId.Value);
                }

                if (conditions.Count > 0)
                {
                    sql += "WHERE " + string.Join(" AND ", conditions) + " ";
                }

                sql += BuildOrderBy(sortField, ascending);
                command.CommandText = sql;

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(Map(reader));
                    }
                }
            }

            return list;
        }

        private static string BuildOrderBy(ProductSortField sortField, bool ascending)
        {
            string column;
            switch (sortField)
            {
                case ProductSortField.StockQuantity:
                    column = "p.stock_quantity";
                    break;
                case ProductSortField.Price:
                    column = "p.price";
                    break;
                case ProductSortField.Discount:
                    column = "p.discount";
                    break;
                default:
                    return "ORDER BY p.name";
            }
            return "ORDER BY " + column + (ascending ? " ASC" : " DESC");
        }

        public static Product GetByArticle(string article)
        {
            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(SelectColumns + "WHERE p.article = @article", connection))
            {
                command.Parameters.AddWithValue("@article", article);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return Map(reader);
                }
            }
            return null;
        }

        public static bool ArticleExists(string article)
        {
            const string sql = "SELECT COUNT(*) FROM product WHERE article = @article";
            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@article", article);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        public static void Insert(Product product)
        {
            const string sql =
                "INSERT INTO product (article, name, description, category_id, manufacturer_id, " +
                "supplier_id, unit_id, price, discount, stock_quantity, photo) " +
                "VALUES (@article, @name, @description, @category, @manufacturer, " +
                "@supplier, @unit, @price, @discount, @stock, @photo)";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                FillParameters(command, product);
                command.ExecuteNonQuery();
            }
        }

        public static void Update(Product product)
        {
            const string sql =
                "UPDATE product SET name = @name, description = @description, " +
                "category_id = @category, manufacturer_id = @manufacturer, " +
                "supplier_id = @supplier, unit_id = @unit, price = @price, " +
                "discount = @discount, stock_quantity = @stock, photo = @photo " +
                "WHERE article = @article";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                FillParameters(command, product);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Проверяет, используется ли товар хотя бы в одном заказе.</summary>
        public static bool IsUsedInOrders(string article)
        {
            const string sql = "SELECT COUNT(*) FROM order_item WHERE product_article = @article";
            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@article", article);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        public static void Delete(string article)
        {
            const string sql = "DELETE FROM product WHERE article = @article";
            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@article", article);
                command.ExecuteNonQuery();
            }
        }

        private static void FillParameters(SqlCommand command, Product product)
        {
            command.Parameters.AddWithValue("@article", product.Article);
            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@description", (object)product.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@category", product.CategoryId);
            command.Parameters.AddWithValue("@manufacturer", product.ManufacturerId);
            command.Parameters.AddWithValue("@supplier", product.SupplierId);
            command.Parameters.AddWithValue("@unit", product.UnitId);
            command.Parameters.AddWithValue("@price", product.Price);
            command.Parameters.AddWithValue("@discount", product.Discount);
            command.Parameters.AddWithValue("@stock", product.StockQuantity);
            command.Parameters.AddWithValue("@photo",
                string.IsNullOrEmpty(product.Photo) ? (object)DBNull.Value : product.Photo);
        }

        private static Product Map(SqlDataReader reader)
        {
            return new Product
            {
                Article = reader.GetString("article"),
                Name = reader.GetString("name"),
                Description = reader["description"] == DBNull.Value ? null : reader.GetString("description"),
                CategoryId = reader.GetInt32("category_id"),
                CategoryName = reader.GetString("category_name"),
                ManufacturerId = reader.GetInt32("manufacturer_id"),
                ManufacturerName = reader.GetString("manufacturer_name"),
                SupplierId = reader.GetInt32("supplier_id"),
                SupplierName = reader.GetString("supplier_name"),
                UnitId = reader.GetInt32("unit_id"),
                UnitName = reader.GetString("unit_name"),
                Price = reader.GetDecimal("price"),
                Discount = reader.GetInt32("discount"),
                StockQuantity = reader.GetInt32("stock_quantity"),
                Photo = reader["photo"] == DBNull.Value ? null : reader.GetString("photo")
            };
        }
    }
}
