using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using StroyMaterialy.Data;
using StroyMaterialy.Models;

namespace StroyMaterialy.Forms
{
    /// <summary>
    /// Список заказов (Модуль 4). Менеджер просматривает заказы,
    /// администратор может добавлять, редактировать и удалять их.
    /// </summary>
    public partial class OrderListForm : Form
    {
        private readonly User _user;
        private bool _initialized;

        public OrderListForm(User user)
        {
            _user = user;
            InitializeComponent();
            AppTheme.Apply(this);

            panelTop.BackColor = AppTheme.Secondary;
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = AppTheme.BaseFont(14f, FontStyle.Bold);

            AppTheme.StyleAccentButton(buttonAdd);
            AppTheme.StyleSecondaryButton(buttonEdit);
            AppTheme.StyleSecondaryButton(buttonDelete);
            AppTheme.StyleSecondaryButton(buttonClose);

            ConfigureGrid();
            ConfigureForRole();

            Load += OrderListForm_Load;
        }

        private void ConfigureForRole()
        {
            // Изменять заказы может только администратор.
            bool isAdmin = _user.IsAdmin;
            buttonAdd.Visible = isAdmin;
            buttonEdit.Visible = isAdmin;
            buttonDelete.Visible = isAdmin;
        }

        private void ConfigureGrid()
        {
            dataGridOrders.AutoGenerateColumns = false;
            dataGridOrders.BackgroundColor = Color.White;
            dataGridOrders.EnableHeadersVisualStyles = false;
            dataGridOrders.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Secondary;
            dataGridOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridOrders.ColumnHeadersDefaultCellStyle.Font = AppTheme.BaseFont(10f, FontStyle.Bold);

            AddColumn("colId", "№", 50);
            AddColumn("colDate", "Дата заказа", 110);
            AddColumn("colDelivery", "Дата выдачи", 110);
            AddColumn("colClient", "Клиент", 200);
            AddColumn("colPickup", "Пункт выдачи", 230);
            AddColumn("colCode", "Код получения", 110);
            AddColumn("colStatus", "Статус", 110);
            AddColumn("colItems", "Позиций", 70);
        }

        private void AddColumn(string name, string header, int width)
        {
            dataGridOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                Width = width
            });
        }

        private void OrderListForm_Load(object sender, EventArgs e)
        {
            _initialized = true;
            ReloadOrders();
        }

        private void ReloadOrders()
        {
            if (!_initialized)
                return;

            try
            {
                List<Order> orders = OrderRepository.GetOrders(textSearch.Text);
                dataGridOrders.Rows.Clear();

                foreach (var order in orders)
                {
                    int index = dataGridOrders.Rows.Add();
                    DataGridViewRow row = dataGridOrders.Rows[index];
                    row.Tag = order;
                    row.Cells["colId"].Value = order.Id;
                    row.Cells["colDate"].Value = order.OrderDate.ToShortDateString();
                    row.Cells["colDelivery"].Value = order.DeliveryDate.HasValue
                        ? order.DeliveryDate.Value.ToShortDateString() : "—";
                    row.Cells["colClient"].Value = order.ClientName;
                    row.Cells["colPickup"].Value = order.PickupAddress;
                    row.Cells["colCode"].Value = order.ReceiveCode;
                    row.Cells["colStatus"].Value = order.StatusName;
                    row.Cells["colItems"].Value = order.ItemsCount;
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            ReloadOrders();
        }

        private Order SelectedOrder()
        {
            if (dataGridOrders.CurrentRow == null)
                return null;
            return dataGridOrders.CurrentRow.Tag as Order;
        }

        private void dataGridOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_user.IsAdmin && e.RowIndex >= 0)
                EditSelectedOrder();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var form = new OrderEditForm(null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    ReloadOrders();
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            EditSelectedOrder();
        }

        private void EditSelectedOrder()
        {
            Order order = SelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Выберите заказ для редактирования.", "Редактирование заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new OrderEditForm(order.Id))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    ReloadOrders();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Order order = SelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Удаление заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                "Удалить заказ № " + order.Id + "?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                OrderRepository.Delete(order.Id);
                ReloadOrders();
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowDbError(Exception ex)
        {
            MessageBox.Show(
                "Ошибка работы с базой данных.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
