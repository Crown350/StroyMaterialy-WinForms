using System.Data;
using System.Data.SqlClient;
using StroyMaterialy.Models;

namespace StroyMaterialy.Data
{
    /// <summary>Доступ к данным пользователей.</summary>
    internal static class UserRepository
    {
        /// <summary>
        /// Проверяет логин и пароль. Возвращает пользователя при успехе либо null.
        /// </summary>
        public static User Authenticate(string login, string password)
        {
            const string sql =
                "SELECT TOP 1 u.id, u.role_id, r.name AS role_name, u.full_name, u.login " +
                "FROM app_user u " +
                "JOIN role r ON r.id = u.role_id " +
                "WHERE u.login = @login AND u.password = @password";

            using (var connection = Database.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);

                using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32("id"),
                            RoleId = reader.GetInt32("role_id"),
                            RoleName = reader.GetString("role_name"),
                            FullName = reader.GetString("full_name"),
                            Login = reader.GetString("login")
                        };
                    }
                }
            }

            return null;
        }
    }
}
