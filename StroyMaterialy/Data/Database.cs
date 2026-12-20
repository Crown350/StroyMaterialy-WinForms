using System;
using System.Configuration;
using System.Data.SqlClient;

namespace StroyMaterialy.Data
{
    /// <summary>
    /// Базовый класс доступа к данным: предоставляет открытое подключение к SQL Server.
    /// Строка подключения хранится в App.config (connectionStrings/StroyDb).
    /// </summary>
    internal static class Database
    {
        private static string ConnectionString
        {
            get
            {
                var settings = ConfigurationManager.ConnectionStrings["StroyDb"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new ConfigurationErrorsException(
                        "Не настроена строка подключения 'StroyDb' в файле App.config.");
                }
                return settings.ConnectionString;
            }
        }

        /// <summary>Создаёт и открывает новое подключение к базе данных.</summary>
        public static SqlConnection GetConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>Проверяет доступность базы данных.</summary>
        public static void TestConnection()
        {
            using (var connection = GetConnection())
            {
                // Успешное открытие соединения означает доступность БД.
            }
        }
    }
}
