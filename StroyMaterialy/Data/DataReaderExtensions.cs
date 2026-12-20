using System;
using System.Data;

namespace StroyMaterialy.Data
{
    /// <summary>
    /// Расширения для чтения значений по имени столбца. SqlDataReader, в отличие
    /// от MySqlDataReader, не предоставляет перегрузок с именем столбца, поэтому
    /// эти методы сохраняют компактность кода выборки данных.
    /// </summary>
    internal static class DataReaderExtensions
    {
        public static int GetInt32(this IDataRecord reader, string name)
        {
            return reader.GetInt32(reader.GetOrdinal(name));
        }

        public static string GetString(this IDataRecord reader, string name)
        {
            return reader.GetString(reader.GetOrdinal(name));
        }

        public static decimal GetDecimal(this IDataRecord reader, string name)
        {
            return reader.GetDecimal(reader.GetOrdinal(name));
        }

        public static DateTime GetDateTime(this IDataRecord reader, string name)
        {
            return reader.GetDateTime(reader.GetOrdinal(name));
        }
    }
}
