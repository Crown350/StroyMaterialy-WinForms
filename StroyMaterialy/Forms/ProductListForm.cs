using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StroyMaterialy.Data;
using StroyMaterialy.Models;

namespace StroyMaterialy.Forms
{
    /// <summary>
    /// Список товаров (Модули 2 и 3). Отображает товары из базы данных с подсветкой
    /// строк, а для менеджера/администратора — поиск, сортировку и фильтрацию.
    /// Администратору доступны добавление, редактирование и удаление товаров.
    /// </summary>
    public partial class ProductListForm : Form
    {
        private readonly User _user;
        private bool _initialized;

        // Кэш изображений товаров, чтобы не читать файлы повторно.
        private readonly Dictionary<string, Image> _imageCache = new Dictionary<string, Image>();
        private Image _placeholder;
        private Font _strikeFont;
        private Font _boldFont;

        public ProductListForm(User user)
        {
            _user = user;
            InitializeComponent();
            AppTheme.Apply(this);

            _placeholder = AppTheme.LoadPlaceholder();

            StyleControls();
            ConfigureGridColumns();
            _strikeFont = new Font(dataGridProducts.DefaultCellStyle.Font ?? AppTheme.BaseFont(),
                FontStyle.Strikeout);
            _boldFont = AppTheme.BaseFont(10f, FontStyle.Bold);
            ConfigureForRole();
            InitFilters();

            Load += ProductListForm_Load;
            FormClosed += ProductListForm_FormClosed;
        }

        private void ProductListForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            dataGridProducts.Rows.Clear();
            foreach (var image in _imageCache.Values)
            {
                if (image != null && !ReferenceEquals(image, _placeholder))
                    image.Dispose();
            }
            _imageCache.Clear();

            if (_placeholder != null)
            {
                _placeholder.Dispose();
                _placeholder = null;
            }
            if (pictureLogo.Image != null)
            {
                pictureLogo.Image.Dispose();
                pictureLogo.Image = null;
            }
            if (_strikeFont != null)
            {
                _strikeFont.Dispose();
                _strikeFont = null;
            }
            if (_boldFont != null)
            {
                _boldFont.Dispose();
                _boldFont = null;
            }
        }

        private void StyleControls()
        {
            panelTop.BackColor = AppTheme.Secondary;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = AppTheme.BaseFont(14f, FontStyle.Bold);
            labelUser.ForeColor = Color.White;
            labelUser.Font = AppTheme.BaseFont(10f, FontStyle.Bold);
            pictureLogo.Image = AppTheme.LoadLogo();

            AppTheme.StyleSecondaryButton(buttonLogout);
            AppTheme.StyleSecondaryButton(buttonOrders);
            AppTheme.StyleAccentButton(buttonAddProduct);
            AppTheme.StyleSecondaryButton(buttonEditProduct);
            AppTheme.StyleSecondaryButton(buttonDeleteProduct);

            labelUser.Text = "Пользователь: " + _user.FullName + "  (" + RoleCaption() + ")";
        }

        private string RoleCaption()
        {
            if (_user.IsAdmin) return "Администратор";
            if (_user.IsManager) return "Менеджер";
            if (_user.IsClient) return "Клиент";
            return "Гость";
        }

        private void ProductListForm_Load(object sender, EventArgs e)
        {
            _initialized = true;
            ReloadProducts();
        }

        /// <summary>Настройка видимости элементов в зависимости от роли пользователя.</summary>
        private void ConfigureForRole()
        {
            bool canManage = _user.IsAdmin || _user.IsManager; // поиск/сортировка/фильтр/заказы
            bool isAdmin = _user.IsAdmin;                       // изменение товаров

            panelTools.Visible = canManage;
            buttonOrders.Visible = canManage;
            buttonAddProduct.Visible = isAdmin;
            buttonEditProduct.Visible = isAdmin;
            buttonDeleteProduct.Visible = isAdmin;
        }

        private void InitFilters()
        {
            // Варианты сортировки.
            comboSort.Items.Add(new SortOption("— без сортировки —", ProductSortField.None));
            comboSort.Items.Add(new SortOption("Количество на складе", ProductSortField.StockQuantity));
            comboSort.Items.Add(new SortOption("Цена", ProductSortField.Price));
            comboSort.Items.Add(new SortOption("Действующая скидка", ProductSortField.Discount));
            comboSort.SelectedIndex = 0;

            comboSortDirection.Items.Add("по возрастанию");
            comboSortDirection.Items.Add("по убыванию");
            comboSortDirection.SelectedIndex = 0;

            LoadManufacturers();
        }

        private void LoadManufacturers()
        {
            comboManufacturer.Items.Clear();
            // Первый элемент сбрасывает фильтр.
            comboManufacturer.Items.Add(new Reference(0, "Все производители"));
            try
            {
                foreach (var m in ReferenceRepository.GetManufacturers())
                    comboManufacturer.Items.Add(m);
            }
            catch
            {
                // Если справочник недоступен, оставляем только «Все производители».
            }
            comboManufacturer.SelectedIndex = 0;
        }

        private void ConfigureGridColumns()
        {
            dataGridProducts.AutoGenerateColumns = false;
            dataGridProducts.RowTemplate.Height = 64;
            dataGridProducts.BackgroundColor = Color.White;
            dataGridProducts.BorderStyle = BorderStyle.None;
            dataGridProducts.EnableHeadersVisualStyles = false;
            dataGridProducts.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Secondary;
            dataGridProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridProducts.ColumnHeadersDefaultCellStyle.Font = AppTheme.BaseFont(10f, FontStyle.Bold);

            var photo = new DataGridViewImageColumn
            {
                Name = "colPhoto",
                HeaderText = "Фото",
                Width = 90,
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };
            dataGridProducts.Columns.Add(photo);

            AddTextColumn("colArticle", "Артикул", 90);
            AddTextColumn("colName", "Наименование", 170);
            AddTextColumn("colCategory", "Категория", 150);
            AddTextColumn("colManufacturer", "Производитель", 120);
            AddTextColumn("colSupplier", "Поставщик", 110);
            AddTextColumn("colPrice", "Цена", 80);
            AddTextColumn("colFinalPrice", "Со скидкой", 90);
            AddTextColumn("colDiscount", "Скидка, %", 80);
            AddTextColumn("colUnit", "Ед. изм.", 70);
            AddTextColumn("colStock", "На складе", 80);

            var desc = AddTextColumn("colDescription", "Описание", 260);
            desc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            desc.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private DataGridViewColumn AddTextColumn(string name, string header, int width)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                Width = width
            };
            dataGridProducts.Columns.Add(col);
            return col;
        }

        // ----- Загрузка и отображение -----

        private void filter_Changed(object sender, EventArgs e)
        {
            // Поиск, сортировка и фильтрация выполняются в реальном времени.
            ReloadProducts();
        }

        private void ReloadProducts()
        {
            if (!_initialized)
                return;

            try
            {
                string search = panelTools.Visible ? textSearch.Text : null;

                int? manufacturerId = null;
                var selectedManufacturer = comboManufacturer.SelectedItem as Reference;
                if (selectedManufacturer != null && selectedManufacturer.Id > 0)
                    manufacturerId = selectedManufacturer.Id;

                ProductSortField sortField = ProductSortField.None;
                var sortOption = comboSort.SelectedItem as SortOption;
                if (sortOption != null)
                    sortField = sortOption.Field;

                bool ascending = comboSortDirection.SelectedIndex != 1;

                List<Product> products = ProductRepository.GetProducts(
                    search, manufacturerId, sortField, ascending);

                PopulateGrid(products);
                labelCount.Text = "Товаров: " + products.Count;
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void PopulateGrid(List<Product> products)
        {
            dataGridProducts.Rows.Clear();

            foreach (var product in products)
            {
                int index = dataGridProducts.Rows.Add();
                DataGridViewRow row = dataGridProducts.Rows[index];
                row.Tag = product;

                row.Cells["colPhoto"].Value = GetProductImage(product.Photo);
                row.Cells["colArticle"].Value = product.Article;
                row.Cells["colName"].Value = product.Name;
                row.Cells["colCategory"].Value = product.CategoryName;
                row.Cells["colManufacturer"].Value = product.ManufacturerName;
                row.Cells["colSupplier"].Value = product.SupplierName;
                row.Cells["colPrice"].Value = product.Price.ToString("N2");
                row.Cells["colFinalPrice"].Value = product.FinalPrice.ToString("N2");
                row.Cells["colDiscount"].Value = product.Discount;
                row.Cells["colUnit"].Value = product.UnitName;
                row.Cells["colStock"].Value = product.StockQuantity;
                row.Cells["colDescription"].Value = product.Description;

                ApplyRowStyle(row, product);
            }
        }

        /// <summary>Подсветка строки и оформление цены по правилам задания.</summary>
        private void ApplyRowStyle(DataGridViewRow row, Product product)
        {
            // Фон строки: нет на складе — голубой; скидка > 12% — #F4A460.
            if (product.IsOutOfStock)
                row.DefaultCellStyle.BackColor = AppTheme.OutOfStockRow;
            else if (product.Discount > 12)
                row.DefaultCellStyle.BackColor = AppTheme.DiscountRow;
            else
                row.DefaultCellStyle.BackColor = Color.White;

            // Если цена снижена: основную цену перечёркиваем красным,
            // итоговую цену показываем чёрным шрифтом.
            if (product.HasDiscount)
            {
                var priceCell = row.Cells["colPrice"];
                priceCell.Style.Font = _strikeFont;
                priceCell.Style.ForeColor = Color.Red;
                priceCell.Style.SelectionForeColor = Color.Red;

                var finalCell = row.Cells["colFinalPrice"];
                finalCell.Style.ForeColor = Color.Black;
                finalCell.Style.Font = _boldFont;
            }
        }

        private Image GetProductImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return _placeholder;

            if (_imageCache.ContainsKey(fileName))
                return _imageCache[fileName];

            Image image = _placeholder;
            try
            {
                string path = ProductImageService.GetSafeImagePath(fileName);
                if (path != null && File.Exists(path))
                    image = ProductImageService.LoadWithoutLock(path);
            }
            catch
            {
                image = _placeholder;
            }

            _imageCache[fileName] = image;
            return image;
        }

        // ----- Действия -----

        private Product SelectedProduct()
        {
            if (dataGridProducts.CurrentRow == null)
                return null;
            return dataGridProducts.CurrentRow.Tag as Product;
        }

        private void dataGridProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Двойной клик открывает товар на редактирование (только администратор).
            if (_user.IsAdmin && e.RowIndex >= 0)
                EditSelectedProduct();
        }

        private void buttonAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductEditForm(null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    ReloadProducts();
            }
        }

        private void buttonEditProduct_Click(object sender, EventArgs e)
        {
            EditSelectedProduct();
        }

        private void EditSelectedProduct()
        {
            Product product = SelectedProduct();
            if (product == null)
            {
                MessageBox.Show("Выберите товар для редактирования.", "Редактирование товара",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Модальное окно само по себе исключает открытие второго окна редактирования.
            using (var form = new ProductEditForm(product.Article))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    ReloadProducts();
            }
        }

        private void buttonDeleteProduct_Click(object sender, EventArgs e)
        {
            Product product = SelectedProduct();
            if (product == null)
            {
                MessageBox.Show("Выберите товар для удаления.", "Удаление товара",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (ProductRepository.IsUsedInOrders(product.Article))
                {
                    MessageBox.Show(
                        "Невозможно удалить товар «" + product.Name + "»: он присутствует в заказах.",
                        "Удаление запрещено",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show(
                    "Удалить товар «" + product.Name + "» (артикул " + product.Article + ")?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                // Удаляем запись из БД и только после успеха — файл изображения.
                ProductRepository.Delete(product.Article);
                if (!string.IsNullOrEmpty(product.Photo))
                {
                    Image cached;
                    if (_imageCache.TryGetValue(product.Photo, out cached))
                    {
                        _imageCache.Remove(product.Photo);
                        if (cached != null && !ReferenceEquals(cached, _placeholder))
                            cached.Dispose();
                    }
                    ProductImageService.DeleteImage(product.Photo);
                }
                ReloadProducts();
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void buttonOrders_Click(object sender, EventArgs e)
        {
            using (var form = new OrderListForm(_user))
            {
                form.ShowDialog(this);
            }
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            // Возврат на окно входа.
            Close();
        }

        private void ShowDbError(Exception ex)
        {
            MessageBox.Show(
                "Ошибка работы с базой данных.\n\n" + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Элемент списка сортировки.</summary>
        private class SortOption
        {
            public string Title { get; private set; }
            public ProductSortField Field { get; private set; }

            public SortOption(string title, ProductSortField field)
            {
                Title = title;
                Field = field;
            }

            public override string ToString()
            {
                return Title;
            }
        }
    }
}
