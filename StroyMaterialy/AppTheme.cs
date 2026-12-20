using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StroyMaterialy
{
    /// <summary>
    /// Единое оформление приложения согласно руководству по стилю (Приложение 3):
    /// основной фон — белый, дополнительный — #DAA520, акцент — #B8860B, шрифт Calibri.
    /// </summary>
    internal static class AppTheme
    {
        public static readonly Color Background = Color.White;            // основной фон
        public static readonly Color Secondary = ColorFromHex("#DAA520"); // дополнительный фон
        public static readonly Color Accent = ColorFromHex("#B8860B");    // акцентирование внимания
        public static readonly Color DiscountRow = ColorFromHex("#F4A460"); // скидка > 12%
        public static readonly Color OutOfStockRow = ColorFromHex("#ADD8E6"); // нет на складе

        public static readonly string FontFamily = "Calibri";

        public static Font BaseFont(float size = 10f, FontStyle style = FontStyle.Regular)
        {
            return new Font(FontFamily, size, style);
        }

        public static Color ColorFromHex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        /// <summary>Применяет фирменное оформление к форме.</summary>
        public static void Apply(Form form)
        {
            form.Font = BaseFont();
            form.BackColor = Background;
            form.Icon = LoadIcon();
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        /// <summary>Оформляет кнопку как акцентную (целевое действие).</summary>
        public static void StyleAccentButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.Font = BaseFont(10f, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        /// <summary>Оформляет кнопку как второстепенную.</summary>
        public static void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = Secondary;
            button.ForeColor = Color.White;
            button.Font = BaseFont(10f);
            button.Cursor = Cursors.Hand;
        }

        private static readonly string BaseDir = AppDomain.CurrentDomain.BaseDirectory;

        public static System.Drawing.Icon LoadIcon()
        {
            try
            {
                string path = Path.Combine(BaseDir, "Resources", "icon.ico");
                if (File.Exists(path))
                    return new System.Drawing.Icon(path);
            }
            catch
            {
                // иконка не критична — игнорируем ошибку загрузки
            }
            return null;
        }

        public static Image LoadLogo()
        {
            return LoadImageSafe(Path.Combine(BaseDir, "Resources", "logo.png"));
        }

        /// <summary>Картинка-заглушка для товаров без изображения.</summary>
        public static Image LoadPlaceholder()
        {
            return LoadImageSafe(Path.Combine(BaseDir, "Resources", "picture.png"));
        }

        private static Image LoadImageSafe(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    // копируем в Bitmap, чтобы закрыть поток и не блокировать файл на диске
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    using (var temp = Image.FromStream(fs))
                        return new Bitmap(temp);
                }
            }
            catch
            {
                // отсутствие изображения не должно ронять приложение
            }
            return null;
        }
    }
}
