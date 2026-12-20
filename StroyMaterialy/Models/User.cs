namespace StroyMaterialy.Models
{
    /// <summary>Пользователь системы.</summary>
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public bool IsAdmin { get { return RoleId == (int)UserRole.Administrator; } }
        public bool IsManager { get { return RoleId == (int)UserRole.Manager; } }
        public bool IsClient { get { return RoleId == (int)UserRole.Client; } }
        public bool IsGuest { get { return RoleId == (int)UserRole.Guest; } }

        /// <summary>Гость — не авторизованный пользователь.</summary>
        public static User Guest()
        {
            return new User
            {
                Id = 0,
                RoleId = (int)UserRole.Guest,
                RoleName = "Гость",
                FullName = "Гость"
            };
        }
    }

    /// <summary>Идентификаторы ролей (совпадают с таблицей role).</summary>
    public enum UserRole
    {
        Guest = 0,
        Administrator = 1,
        Manager = 2,
        Client = 3
    }
}
