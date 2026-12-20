using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StroyMaterialy.Data;
using StroyMaterialy.Models;

namespace StroyMaterialy.Forms
{
    /// <summary>
    /// Форма добавления / редактирования товара (Модуль 3).
    /// Открывается модально, что исключает одновременное открытие нескольких окон.
    /// </summary>
    public partial class ProductEditForm : Form
    {
        private readonly string _article;        // null — режим добавления
        private readonly bool _isEdit;
        private Product _product;

        private string _currentPhoto;            // имя файла из БД
        private string _newImageSourcePath;      // выбранный новый файл (ещё не сохранён)
        private bool _imageChanged;

        public ProductEditForm(string article)
        {
            _article = article;
            _isEdit = !string.IsNullOrEmpty(article);
            InitializeComponent();
            AppTheme.Apply(this);
            AppTheme.StyleAccentButton(buttonSave);
            AppTheme.StyleSecondaryButton(buttonCancel);

            Text = _isEdit ? "Редактирование товара" : "Добавление товара";

            Load += ProductEditForm_Load;
            FormClosed += ProductEditForm_FormClosed;
        }

        private void ProductEditForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ReplacePreviewImage(null);
        }

        private void ReplacePreviewImage(Image nextImage)
        {
            Image previous = pictureBoxPhoto.Image;
            pictureBoxPhoto.Image = nextImage;
            if (previous != null)
                previous.Dispose();
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadReferences();

                if (_isEdit)
                {
                    LoadProduct();
                }
                else
                {
                    // Артикул задаётся администратором при добавлении нового товара.
                    pictureBoxPhoto.Image = AppTheme.LoadPlaceholder();
                    if (comboCategory.Items.Count > 0) comboCategory.SelectedIndex = 0;
                    if (comboManufacturer.Items.Count > 0) comboManufacturer.SelectedIndex = 0;
                    if (comboSupplier.Items.Count > 0) comboSupplier.SelectedIndex = 0;
                    if (comboUnit.Items.Count > 0) comboUnit.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить данные.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadReferences()
        {
            comboCategory.DataSource = ReferenceRepository.GetCategories();
            comboManufacturer.DataSource = ReferenceRepository.GetManufacturers();
            comboSupplier.DataSource = ReferenceRepository.GetSuppliers();
            comboUnit.DataSource = ReferenceRepository.GetUnits();
        }

        private void LoadProduct()
        {
            _product = ProductRepository.GetByArticle(_article);
            if (_product == null)
            {
                MessageBox.Show("Товар не найден.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            // При редактировании артикул доступен только для чтения.
            textArticle.Text = _product.Article;
            textArticle.ReadOnly = true;

            textName.Text = _product.Name;
            textDescription.Text = _product.Description;
            SelectReference(comboCategory, _product.CategoryId);
            SelectReference(comboManufacturer, _product.ManufacturerId);
            SelectReference(comboSupplier, _product.SupplierId);
            SelectReference(comboUnit, _product.UnitId);
            numericPrice.Value = ClampDecimal(numericPrice, _product.Price);
            numericDiscount.Value = ClampDecimal(numericDiscount, _product.Discount);
            numericStock.Value = ClampDecimal(numericStock, _product.StockQuantity);

            _currentPhoto = _product.Photo;
            ShowStoredImage(_currentPhoto);
        }

        private static decimal ClampDecimal(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum) return control.Minimum;
            if (value > control.Maximum) return control.Maximum;
            return value;
        }

        private static void SelectReference(ComboBox combo, int id)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                var reference = combo.Items[i] as Reference;
                if (reference != null && reference.Id == id)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private void ShowStoredImage(string fileName)
        {
            try
            {
                string path = ProductImageService.GetSafeImagePath(fileName);
                if (path != null && File.Exists(path))
                {
                    ReplacePreviewImage(ProductImageService.LoadWithoutLock(path));
                    return;
                }
            }
            catch
            {
                // При повреждённом файле показываем заглушку.
            }
            // Заглушка при отсутствии изображения.
            ReplacePreviewImage(AppTheme.LoadPlaceholder());
        }

        private void buttonChoosePhoto_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Выбор изображения товара";
                dialog.Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    // Показываем предпросмотр выбранного файла без блокировки.
                    ReplacePreviewImage(ProductImageService.LoadWithoutLock(dialog.FileName));

                    _newImageSourcePath = dialog.FileName;
                    _imageChanged = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Не удалось открыть изображение.\n\n" + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            string newlySavedPhoto = null;
            string previousPhoto = _currentPhoto;

            try
            {
                if (!ValidateInput())
                    return;

                string photoFileName = _currentPhoto;

                // Сначала сохраняем новое изображение, а старое удаляем только после успеха БД.
                if (_imageChanged && !string.IsNullOrEmpty(_newImageSourcePath))
                {
                    newlySavedPhoto = ProductImageService.SaveImage(_newImageSourcePath);
                    photoFileName = newlySavedPhoto;
                }

                var product = new Product
                {
                    Article = textArticle.Text.Trim(),
                    Name = textName.Text.Trim(),
                    Description = textDescription.Text.Trim(),
                    CategoryId = ((Reference)comboCategory.SelectedItem).Id,
                    ManufacturerId = ((Reference)comboManufacturer.SelectedItem).Id,
                    SupplierId = ((Reference)comboSupplier.SelectedItem).Id,
                    UnitId = ((Reference)comboUnit.SelectedItem).Id,
                    Price = numericPrice.Value,
                    Discount = (int)numericDiscount.Value,
                    StockQuantity = (int)numericStock.Value,
                    Photo = photoFileName
                };

                if (_isEdit)
                    ProductRepository.Update(product);
                else
                    ProductRepository.Insert(product);

                if (newlySavedPhoto != null && !string.IsNullOrEmpty(previousPhoto))
                    ProductImageService.DeleteImage(previousPhoto);

                _currentPhoto = photoFileName;
                _newImageSourcePath = null;
                _imageChanged = false;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Не оставляем файл-сироту, если запись в БД завершилась ошибкой.
                if (newlySavedPhoto != null)
                    ProductImageService.DeleteImage(newlySavedPhoto);

                MessageBox.Show(
                    "Не удалось сохранить товар.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Проверка корректности введённых данных.</summary>
        private bool ValidateInput()
        {
            string article = textArticle.Text.Trim();

            if (!_isEdit)
            {
                if (string.IsNullOrEmpty(article))
                {
                    ShowValidation("Введите артикул товара.", textArticle);
                    return false;
                }
                if (ProductRepository.ArticleExists(article))
                {
                    ShowValidation("Товар с таким артикулом уже существует.", textArticle);
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                ShowValidation("Введите наименование товара.", textName);
                return false;
            }

            if (comboCategory.SelectedItem == null || comboManufacturer.SelectedItem == null ||
                comboSupplier.SelectedItem == null || comboUnit.SelectedItem == null)
            {
                ShowValidation("Заполните категорию, производителя, поставщика и единицу измерения.", null);
                return false;
            }

            // Цена и количество не могут быть отрицательными — гарантируется
            // ограничениями NumericUpDown (Minimum = 0), здесь только дополнительная проверка.
            if (numericPrice.Value < 0)
            {
                ShowValidation("Цена не может быть отрицательной.", numericPrice);
                return false;
            }
            if (numericStock.Value < 0)
            {
                ShowValidation("Количество на складе не может быть отрицательным.", numericStock);
                return false;
            }

            return true;
        }

        private void ShowValidation(string message, Control focus)
        {
            MessageBox.Show(message, "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (focus != null)
                focus.Focus();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
