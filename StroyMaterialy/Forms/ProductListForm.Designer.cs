namespace StroyMaterialy.Forms
{
    partial class ProductListForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelUser = new System.Windows.Forms.Label();
            this.buttonLogout = new System.Windows.Forms.Button();
            this.panelTools = new System.Windows.Forms.Panel();
            this.labelSearch = new System.Windows.Forms.Label();
            this.textSearch = new System.Windows.Forms.TextBox();
            this.labelManufacturer = new System.Windows.Forms.Label();
            this.comboManufacturer = new System.Windows.Forms.ComboBox();
            this.labelSort = new System.Windows.Forms.Label();
            this.comboSort = new System.Windows.Forms.ComboBox();
            this.comboSortDirection = new System.Windows.Forms.ComboBox();
            this.buttonOrders = new System.Windows.Forms.Button();
            this.buttonAddProduct = new System.Windows.Forms.Button();
            this.buttonEditProduct = new System.Windows.Forms.Button();
            this.buttonDeleteProduct = new System.Windows.Forms.Button();
            this.dataGridProducts = new System.Windows.Forms.DataGridView();
            this.labelCount = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            this.panelTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProducts)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // panelTop
            //
            this.panelTop.Controls.Add(this.pictureLogo);
            this.panelTop.Controls.Add(this.labelTitle);
            this.panelTop.Controls.Add(this.labelUser);
            this.panelTop.Controls.Add(this.buttonLogout);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 64);
            //
            // pictureLogo
            //
            this.pictureLogo.Location = new System.Drawing.Point(8, 6);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Size = new System.Drawing.Size(90, 52);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLogo.TabStop = false;
            //
            // labelTitle
            //
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(110, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Text = "Список товаров";
            //
            // labelUser
            //
            this.labelUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelUser.Location = new System.Drawing.Point(370, 18);
            this.labelUser.Name = "labelUser";
            this.labelUser.Size = new System.Drawing.Size(500, 26);
            this.labelUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // buttonLogout
            //
            this.buttonLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLogout.Location = new System.Drawing.Point(880, 18);
            this.buttonLogout.Name = "buttonLogout";
            this.buttonLogout.Size = new System.Drawing.Size(110, 30);
            this.buttonLogout.Text = "Выход";
            this.buttonLogout.Click += new System.EventHandler(this.buttonLogout_Click);
            //
            // panelTools
            //
            this.panelTools.Controls.Add(this.labelSearch);
            this.panelTools.Controls.Add(this.textSearch);
            this.panelTools.Controls.Add(this.labelManufacturer);
            this.panelTools.Controls.Add(this.comboManufacturer);
            this.panelTools.Controls.Add(this.labelSort);
            this.panelTools.Controls.Add(this.comboSort);
            this.panelTools.Controls.Add(this.comboSortDirection);
            this.panelTools.Controls.Add(this.buttonAddProduct);
            this.panelTools.Controls.Add(this.buttonEditProduct);
            this.panelTools.Controls.Add(this.buttonDeleteProduct);
            this.panelTools.Controls.Add(this.buttonOrders);
            this.panelTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTools.Location = new System.Drawing.Point(0, 64);
            this.panelTools.Name = "panelTools";
            this.panelTools.Size = new System.Drawing.Size(1000, 80);
            //
            // labelSearch
            //
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(8, 12);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Text = "Поиск:";
            //
            // textSearch
            //
            this.textSearch.Location = new System.Drawing.Point(60, 9);
            this.textSearch.Name = "textSearch";
            this.textSearch.Size = new System.Drawing.Size(260, 25);
            this.textSearch.TextChanged += new System.EventHandler(this.filter_Changed);
            //
            // labelManufacturer
            //
            this.labelManufacturer.AutoSize = true;
            this.labelManufacturer.Location = new System.Drawing.Point(340, 12);
            this.labelManufacturer.Name = "labelManufacturer";
            this.labelManufacturer.Text = "Производитель:";
            //
            // comboManufacturer
            //
            this.comboManufacturer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboManufacturer.Location = new System.Drawing.Point(450, 9);
            this.comboManufacturer.Name = "comboManufacturer";
            this.comboManufacturer.Size = new System.Drawing.Size(220, 25);
            this.comboManufacturer.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            //
            // labelSort
            //
            this.labelSort.AutoSize = true;
            this.labelSort.Location = new System.Drawing.Point(8, 48);
            this.labelSort.Name = "labelSort";
            this.labelSort.Text = "Сортировка:";
            //
            // comboSort
            //
            this.comboSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSort.Location = new System.Drawing.Point(90, 45);
            this.comboSort.Name = "comboSort";
            this.comboSort.Size = new System.Drawing.Size(230, 25);
            this.comboSort.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            //
            // comboSortDirection
            //
            this.comboSortDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSortDirection.Location = new System.Drawing.Point(330, 45);
            this.comboSortDirection.Name = "comboSortDirection";
            this.comboSortDirection.Size = new System.Drawing.Size(180, 25);
            this.comboSortDirection.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            //
            // buttonOrders
            //
            this.buttonOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOrders.Location = new System.Drawing.Point(700, 8);
            this.buttonOrders.Name = "buttonOrders";
            this.buttonOrders.Size = new System.Drawing.Size(140, 30);
            this.buttonOrders.Text = "Заказы";
            this.buttonOrders.Click += new System.EventHandler(this.buttonOrders_Click);
            //
            // buttonAddProduct
            //
            this.buttonAddProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAddProduct.Location = new System.Drawing.Point(850, 8);
            this.buttonAddProduct.Name = "buttonAddProduct";
            this.buttonAddProduct.Size = new System.Drawing.Size(140, 30);
            this.buttonAddProduct.Text = "Добавить товар";
            this.buttonAddProduct.Click += new System.EventHandler(this.buttonAddProduct_Click);
            //
            // buttonEditProduct
            //
            this.buttonEditProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonEditProduct.Location = new System.Drawing.Point(700, 44);
            this.buttonEditProduct.Name = "buttonEditProduct";
            this.buttonEditProduct.Size = new System.Drawing.Size(140, 30);
            this.buttonEditProduct.Text = "Редактировать";
            this.buttonEditProduct.Click += new System.EventHandler(this.buttonEditProduct_Click);
            //
            // buttonDeleteProduct
            //
            this.buttonDeleteProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDeleteProduct.Location = new System.Drawing.Point(850, 44);
            this.buttonDeleteProduct.Name = "buttonDeleteProduct";
            this.buttonDeleteProduct.Size = new System.Drawing.Size(140, 30);
            this.buttonDeleteProduct.Text = "Удалить товар";
            this.buttonDeleteProduct.Click += new System.EventHandler(this.buttonDeleteProduct_Click);
            //
            // dataGridProducts
            //
            this.dataGridProducts.AllowUserToAddRows = false;
            this.dataGridProducts.AllowUserToDeleteRows = false;
            this.dataGridProducts.AllowUserToResizeRows = false;
            this.dataGridProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridProducts.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridProducts.Location = new System.Drawing.Point(0, 144);
            this.dataGridProducts.MultiSelect = false;
            this.dataGridProducts.Name = "dataGridProducts";
            this.dataGridProducts.ReadOnly = true;
            this.dataGridProducts.RowHeadersVisible = false;
            this.dataGridProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridProducts.Size = new System.Drawing.Size(1000, 462);
            this.dataGridProducts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridProducts_CellDoubleClick);
            //
            // panelBottom
            //
            this.panelBottom.Controls.Add(this.labelCount);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 606);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1000, 28);
            //
            // labelCount
            //
            this.labelCount.AutoSize = true;
            this.labelCount.Location = new System.Drawing.Point(8, 5);
            this.labelCount.Name = "labelCount";
            this.labelCount.Text = "Товаров: 0";
            //
            // ProductListForm
            //
            this.ClientSize = new System.Drawing.Size(1000, 634);
            this.Controls.Add(this.dataGridProducts);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTools);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "ProductListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Список товаров — СтройМатериалы";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            this.panelTools.ResumeLayout(false);
            this.panelTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProducts)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.Button buttonLogout;
        private System.Windows.Forms.Panel panelTools;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.TextBox textSearch;
        private System.Windows.Forms.Label labelManufacturer;
        private System.Windows.Forms.ComboBox comboManufacturer;
        private System.Windows.Forms.Label labelSort;
        private System.Windows.Forms.ComboBox comboSort;
        private System.Windows.Forms.ComboBox comboSortDirection;
        private System.Windows.Forms.Button buttonOrders;
        private System.Windows.Forms.Button buttonAddProduct;
        private System.Windows.Forms.Button buttonEditProduct;
        private System.Windows.Forms.Button buttonDeleteProduct;
        private System.Windows.Forms.DataGridView dataGridProducts;
        private System.Windows.Forms.Label labelCount;
        private System.Windows.Forms.Panel panelBottom;
    }
}
