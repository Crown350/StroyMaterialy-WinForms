using System;
using System.Collections.Generic;
using System.Windows.Forms;
using StroyMaterialy.Data;
using StroyMaterialy.Models;

namespace StroyMaterialy.Forms
{
    /// <summary>
    /// Форма добавления / редактирования заказа (Модуль 4).
    /// Открывается модально из списка заказов.
    /// </summary>
    public partial class OrderEditForm : Form
    {
        private readonly int? _orderId;          // null — режим добавления
        private readonly bool _isEdit;

        private readonly List<OrderItem> _items = new List<OrderItem>();

        public OrderEditForm(int? orderId)
        {
            _orderId = orderId;
            _isEdit = orderId.HasValue;
            InitializeComponent();
            AppTheme.Apply(this);
            AppTheme.StyleAccentButton(buttonSave);
            AppTheme.StyleSecondaryButton(buttonCancel);
            AppTheme.StyleSecondaryButton(buttonAddItem);
            AppTheme.StyleSecondaryButton(buttonRemoveItem);

            Text = _isEdit ? "Редактирование заказа" : "Добавление заказа";

            ConfigureItemsGrid();
            Load += OrderEditForm_Load;
        }

        private void ConfigureItemsGrid()
        {
            dataGridItems.AutoGenerateColumns = false;
            dataGridItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colItemProduct",
                HeaderText = "Товар",
                Width = 380
            });
            dataGridItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colItemQuantity",
                HeaderText = "Кол-во",
                Width = 100
            });
        }

        private void OrderEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                comboClient.DataSource = ReferenceRepository.GetClients();
                comboPickup.DataSource = ReferenceRepository.GetPickupPoints();
                comboStatus.DataSource = ReferenceRepository.GetOrderStatuses();
                LoadProductsCombo();

                if (_isEdit)
                    LoadOrder();
                else
                    dateDelivery.Value = DateTime.Today.AddDays(1);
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

        private void LoadProductsCombo()
        {
            comboProduct.Items.Clear();
            foreach (var product in ProductRepository.GetProducts())
                comboProduct.Items.Add(new ProductOption(product));
            if (comboProduct.Items.Count > 0)
                comboProduct.SelectedIndex = 0;
        }

        private void LoadOrder()
        {
            Order order = OrderRepository.GetById(_orderId.Value);
            if (order == null)
            {
                MessageBox.Show("Заказ не найден.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            dateOrder.Value = order.OrderDate;
            if (order.DeliveryDate.HasValue)
            {
                dateDelivery.Value = order.DeliveryDate.Value;
                checkNoDelivery.Checked = false;
            }
            else
            {
                checkNoDelivery.Checked = true;
            }

            SelectById(comboClient, order.ClientId);
            SelectPickup(comboPickup, order.PickupPointId);
            SelectById(comboStatus, order.StatusId);
            textCode.Text = order.ReceiveCode;

            _items.Clear();
            _items.AddRange(order.Items);
            RefreshItemsGrid();
        }

        private static void SelectById(ComboBox combo, int id)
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

        private static void SelectPickup(ComboBox combo, int id)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                var point = combo.Items[i] as PickupPoint;
                if (point != null && point.Id == id)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private void checkNoDelivery_CheckedChanged(object sender, EventArgs e)
        {
            // При отсутствии даты выдачи поле выбора даты блокируется.
            dateDelivery.Enabled = !checkNoDelivery.Checked;
        }

        // ----- Управление позициями заказа -----

        private void buttonAddItem_Click(object sender, EventArgs e)
        {
            var option = comboProduct.SelectedItem as ProductOption;
            if (option == null)
            {
                MessageBox.Show("Выберите товар.", "Состав заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int quantity = (int)numericQuantity.Value;

            // Если товар уже есть в заказе — увеличиваем количество.
            OrderItem existing = _items.Find(i => i.ProductArticle == option.Product.Article);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _items.Add(new OrderItem
                {
                    ProductArticle = option.Product.Article,
                    ProductName = option.Product.Name,
                    Quantity = quantity
                });
            }

            RefreshItemsGrid();
        }

        private void buttonRemoveItem_Click(object sender, EventArgs e)
        {
            if (dataGridItems.CurrentRow == null)
            {
                MessageBox.Show("Выберите позицию для удаления.", "Состав заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = dataGridItems.CurrentRow.Tag as OrderItem;
            if (item != null)
            {
                _items.Remove(item);
                RefreshItemsGrid();
            }
        }

        private void RefreshItemsGrid()
        {
            dataGridItems.Rows.Clear();
            foreach (var item in _items)
            {
                int index = dataGridItems.Rows.Add();
                DataGridViewRow row = dataGridItems.Rows[index];
                row.Tag = item;
                row.Cells["colItemProduct"].Value = item.ProductArticle + " — " + item.ProductName;
                row.Cells["colItemQuantity"].Value = item.Quantity;
            }
        }

        // ----- Сохранение -----

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var order = new Order
                {
                    OrderDate = dateOrder.Value.Date,
                    DeliveryDate = checkNoDelivery.Checked ? (DateTime?)null : dateDelivery.Value.Date,
                    ClientId = ((Reference)comboClient.SelectedItem).Id,
                    PickupPointId = ((PickupPoint)comboPickup.SelectedItem).Id,
                    StatusId = ((Reference)comboStatus.SelectedItem).Id,
                    ReceiveCode = textCode.Text.Trim(),
                    Items = _items
                };

                if (_isEdit)
                {
                    order.Id = _orderId.Value;
                    OrderRepository.Update(order);
                }
                else
                {
                    OrderRepository.Insert(order);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить заказ.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (comboClient.SelectedItem == null || comboPickup.SelectedItem == null ||
                comboStatus.SelectedItem == null)
            {
                ShowValidation("Заполните клиента, пункт выдачи и статус заказа.");
                return false;
            }

            if (!checkNoDelivery.Checked && dateDelivery.Value.Date < dateOrder.Value.Date)
            {
                ShowValidation("Дата выдачи не может быть раньше даты заказа.");
                return false;
            }

            if (_items.Count == 0)
            {
                ShowValidation("Добавьте хотя бы один товар в заказ.");
                return false;
            }

            return true;
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(message, "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>Элемент выпадающего списка товаров.</summary>
        private class ProductOption
        {
            public Product Product { get; private set; }

            public ProductOption(Product product)
            {
                Product = product;
            }

            public override string ToString()
            {
                return Product.Article + " — " + Product.Name;
            }
        }
    }
}
