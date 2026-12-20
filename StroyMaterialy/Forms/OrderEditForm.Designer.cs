namespace StroyMaterialy.Forms
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelOrderDate = new System.Windows.Forms.Label();
            this.dateOrder = new System.Windows.Forms.DateTimePicker();
            this.labelDelivery = new System.Windows.Forms.Label();
            this.dateDelivery = new System.Windows.Forms.DateTimePicker();
            this.checkNoDelivery = new System.Windows.Forms.CheckBox();
            this.labelClient = new System.Windows.Forms.Label();
            this.comboClient = new System.Windows.Forms.ComboBox();
            this.labelPickup = new System.Windows.Forms.Label();
            this.comboPickup = new System.Windows.Forms.ComboBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.comboStatus = new System.Windows.Forms.ComboBox();
            this.labelCode = new System.Windows.Forms.Label();
            this.textCode = new System.Windows.Forms.TextBox();
            this.groupItems = new System.Windows.Forms.GroupBox();
            this.dataGridItems = new System.Windows.Forms.DataGridView();
            this.comboProduct = new System.Windows.Forms.ComboBox();
            this.numericQuantity = new System.Windows.Forms.NumericUpDown();
            this.buttonAddItem = new System.Windows.Forms.Button();
            this.buttonRemoveItem = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.groupItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).BeginInit();
            this.SuspendLayout();
            //
            // labelOrderDate
            //
            this.labelOrderDate.AutoSize = true;
            this.labelOrderDate.Location = new System.Drawing.Point(20, 24);
            this.labelOrderDate.Name = "labelOrderDate";
            this.labelOrderDate.Text = "Дата заказа:";
            //
            // dateOrder
            //
            this.dateOrder.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateOrder.Location = new System.Drawing.Point(160, 21);
            this.dateOrder.Name = "dateOrder";
            this.dateOrder.Size = new System.Drawing.Size(150, 25);
            //
            // labelDelivery
            //
            this.labelDelivery.AutoSize = true;
            this.labelDelivery.Location = new System.Drawing.Point(20, 58);
            this.labelDelivery.Name = "labelDelivery";
            this.labelDelivery.Text = "Дата выдачи:";
            //
            // dateDelivery
            //
            this.dateDelivery.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateDelivery.Location = new System.Drawing.Point(160, 55);
            this.dateDelivery.Name = "dateDelivery";
            this.dateDelivery.Size = new System.Drawing.Size(150, 25);
            //
            // checkNoDelivery
            //
            this.checkNoDelivery.AutoSize = true;
            this.checkNoDelivery.Location = new System.Drawing.Point(320, 58);
            this.checkNoDelivery.Name = "checkNoDelivery";
            this.checkNoDelivery.Text = "не указана";
            this.checkNoDelivery.CheckedChanged += new System.EventHandler(this.checkNoDelivery_CheckedChanged);
            //
            // labelClient
            //
            this.labelClient.AutoSize = true;
            this.labelClient.Location = new System.Drawing.Point(20, 92);
            this.labelClient.Name = "labelClient";
            this.labelClient.Text = "Клиент:";
            //
            // comboClient
            //
            this.comboClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboClient.Location = new System.Drawing.Point(160, 89);
            this.comboClient.Name = "comboClient";
            this.comboClient.Size = new System.Drawing.Size(280, 25);
            //
            // labelPickup
            //
            this.labelPickup.AutoSize = true;
            this.labelPickup.Location = new System.Drawing.Point(20, 126);
            this.labelPickup.Name = "labelPickup";
            this.labelPickup.Text = "Адрес пункта выдачи:";
            //
            // comboPickup
            //
            this.comboPickup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPickup.Location = new System.Drawing.Point(160, 123);
            this.comboPickup.Name = "comboPickup";
            this.comboPickup.Size = new System.Drawing.Size(280, 25);
            //
            // labelStatus
            //
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(20, 160);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Text = "Статус заказа:";
            //
            // comboStatus
            //
            this.comboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboStatus.Location = new System.Drawing.Point(160, 157);
            this.comboStatus.Name = "comboStatus";
            this.comboStatus.Size = new System.Drawing.Size(280, 25);
            //
            // labelCode
            //
            this.labelCode.AutoSize = true;
            this.labelCode.Location = new System.Drawing.Point(20, 194);
            this.labelCode.Name = "labelCode";
            this.labelCode.Text = "Код получения:";
            //
            // textCode
            //
            this.textCode.Location = new System.Drawing.Point(160, 191);
            this.textCode.MaxLength = 20;
            this.textCode.Name = "textCode";
            this.textCode.Size = new System.Drawing.Size(150, 25);
            //
            // groupItems
            //
            this.groupItems.Controls.Add(this.dataGridItems);
            this.groupItems.Controls.Add(this.comboProduct);
            this.groupItems.Controls.Add(this.numericQuantity);
            this.groupItems.Controls.Add(this.buttonAddItem);
            this.groupItems.Controls.Add(this.buttonRemoveItem);
            this.groupItems.Location = new System.Drawing.Point(20, 230);
            this.groupItems.Name = "groupItems";
            this.groupItems.Size = new System.Drawing.Size(540, 230);
            this.groupItems.TabStop = false;
            this.groupItems.Text = "Состав заказа";
            //
            // dataGridItems
            //
            this.dataGridItems.AllowUserToAddRows = false;
            this.dataGridItems.AllowUserToDeleteRows = false;
            this.dataGridItems.AllowUserToResizeRows = false;
            this.dataGridItems.Location = new System.Drawing.Point(12, 24);
            this.dataGridItems.MultiSelect = false;
            this.dataGridItems.Name = "dataGridItems";
            this.dataGridItems.ReadOnly = true;
            this.dataGridItems.RowHeadersVisible = false;
            this.dataGridItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridItems.Size = new System.Drawing.Size(516, 150);
            //
            // comboProduct
            //
            this.comboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProduct.Location = new System.Drawing.Point(12, 186);
            this.comboProduct.Name = "comboProduct";
            this.comboProduct.Size = new System.Drawing.Size(280, 25);
            //
            // numericQuantity
            //
            this.numericQuantity.Location = new System.Drawing.Point(300, 186);
            this.numericQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numericQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericQuantity.Name = "numericQuantity";
            this.numericQuantity.Size = new System.Drawing.Size(70, 25);
            this.numericQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // buttonAddItem
            //
            this.buttonAddItem.Location = new System.Drawing.Point(378, 185);
            this.buttonAddItem.Name = "buttonAddItem";
            this.buttonAddItem.Size = new System.Drawing.Size(75, 27);
            this.buttonAddItem.Text = "Добавить";
            this.buttonAddItem.Click += new System.EventHandler(this.buttonAddItem_Click);
            //
            // buttonRemoveItem
            //
            this.buttonRemoveItem.Location = new System.Drawing.Point(456, 185);
            this.buttonRemoveItem.Name = "buttonRemoveItem";
            this.buttonRemoveItem.Size = new System.Drawing.Size(72, 27);
            this.buttonRemoveItem.Text = "Убрать";
            this.buttonRemoveItem.Click += new System.EventHandler(this.buttonRemoveItem_Click);
            //
            // buttonSave
            //
            this.buttonSave.Location = new System.Drawing.Point(300, 472);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(125, 38);
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //
            // buttonCancel
            //
            this.buttonCancel.Location = new System.Drawing.Point(435, 472);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(125, 38);
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            //
            // OrderEditForm
            //
            this.AcceptButton = this.buttonSave;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(584, 531);
            this.Controls.Add(this.labelOrderDate);
            this.Controls.Add(this.dateOrder);
            this.Controls.Add(this.labelDelivery);
            this.Controls.Add(this.dateDelivery);
            this.Controls.Add(this.checkNoDelivery);
            this.Controls.Add(this.labelClient);
            this.Controls.Add(this.comboClient);
            this.Controls.Add(this.labelPickup);
            this.Controls.Add(this.comboPickup);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.comboStatus);
            this.Controls.Add(this.labelCode);
            this.Controls.Add(this.textCode);
            this.Controls.Add(this.groupItems);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderEditForm";
            this.Text = "Заказ";
            this.groupItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelOrderDate;
        private System.Windows.Forms.DateTimePicker dateOrder;
        private System.Windows.Forms.Label labelDelivery;
        private System.Windows.Forms.DateTimePicker dateDelivery;
        private System.Windows.Forms.CheckBox checkNoDelivery;
        private System.Windows.Forms.Label labelClient;
        private System.Windows.Forms.ComboBox comboClient;
        private System.Windows.Forms.Label labelPickup;
        private System.Windows.Forms.ComboBox comboPickup;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox comboStatus;
        private System.Windows.Forms.Label labelCode;
        private System.Windows.Forms.TextBox textCode;
        private System.Windows.Forms.GroupBox groupItems;
        private System.Windows.Forms.DataGridView dataGridItems;
        private System.Windows.Forms.ComboBox comboProduct;
        private System.Windows.Forms.NumericUpDown numericQuantity;
        private System.Windows.Forms.Button buttonAddItem;
        private System.Windows.Forms.Button buttonRemoveItem;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
    }
}
