using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace StroyMaterialy.Data
{
    /// <summary>
    /// Работа с изображениями товаров: каталог хранения, сохранение с ограничением
    /// размера (300×200) и удаление файлов.
    /// </summary>
    internal static class ProductImageService
    {
        private const int MaxWidth = 300;
        private const int MaxHeight = 200;

        /// <summary>Возвращает (и создаёт при необходимости) папку с изображениями товаров.</summary>
        public static string GetImagesFolder()
        {
            string folderName = ConfigurationManager.AppSettings["ProductImagesFolder"];
            if (string.IsNullOrWhiteSpace(folderName))
                folderName = "ProductImages";

            string fullPath = Path.IsPathRooted(folderName)
                ? folderName
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);

            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);

            return fullPath;
        }

        /// <summary>
        /// Сохраняет выбранное изображение в папку приложения с ограничением размера
        /// 300×200 пикселей. Возвращает имя сохранённого файла (для хранения в БД).
        /// </summary>
        public static string SaveImage(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
                throw new FileNotFoundException("Файл изображения не найден.", sourcePath);

            string folder = GetImagesFolder();
            string fileName = Guid.NewGuid().ToString("N") + ".png";
            string destination = Path.Combine(folder, fileName);

            using (var original = LoadWithoutLock(sourcePath))
            using (var resized = ResizeWithin(original, MaxWidth, MaxHeight))
            {
                resized.Save(destination, ImageFormat.Png);
            }

            return fileName;
        }

        /// <summary>
        /// Возвращает безопасный полный путь к файлу изображения внутри каталога
        /// изображений либо null, если имя пустое или выходит за пределы каталога.
        /// </summary>
        public static string GetSafeImagePath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            string baseDir = Path.GetFullPath(GetImagesFolder())
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string fullPath = Path.GetFullPath(Path.Combine(baseDir, fileName));

            return fullPath.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase)
                ? fullPath
                : null;
        }

        /// <summary>Удаляет файл изображения товара из папки приложения.</summary>
        public static void DeleteImage(string fileName)
        {
            string path = GetSafeImagePath(fileName);
            if (path == null)
                return;

            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // Невозможность удалить файл не должна прерывать операцию с БД.
            }
        }

        public static Image LoadWithoutLock(string path)
        {
            // Копируем в Bitmap, чтобы закрыть поток и не удерживать блокировку файла.
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (var temp = Image.FromStream(fs))
                return new Bitmap(temp);
        }

        /// <summary>Масштабирует изображение, чтобы оно поместилось в заданные размеры.</summary>
        private static Bitmap ResizeWithin(Image source, int maxWidth, int maxHeight)
        {
            double ratio = Math.Min(
                (double)maxWidth / source.Width,
                (double)maxHeight / source.Height);

            // Не увеличиваем маленькие изображения.
            if (ratio > 1.0)
                ratio = 1.0;

            int width = Math.Max(1, (int)Math.Round(source.Width * ratio));
            int height = Math.Max(1, (int)Math.Round(source.Height * ratio));

            var bitmap = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(source, 0, 0, width, height);
            }
            return bitmap;
        }
    }
}
