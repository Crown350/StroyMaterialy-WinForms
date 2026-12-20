namespace StroyMaterialy.Forms
{
    partial class ProductEditForm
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
            this.pictureBoxPhoto = new System.Windows.Forms.PictureBox();
            this.buttonChoosePhoto = new System.Windows.Forms.Button();
            this.labelArticle = new System.Windows.Forms.Label();
            this.textArticle = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textName = new System.Windows.Forms.TextBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.comboCategory = new System.Windows.Forms.ComboBox();
            this.labelManufacturer = new System.Windows.Forms.Label();
            this.comboManufacturer = new System.Windows.Forms.ComboBox();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.comboSupplier = new System.Windows.Forms.ComboBox();
            this.labelUnit = new System.Windows.Forms.Label();
            this.comboUnit = new System.Windows.Forms.ComboBox();
            this.labelPrice = new System.Windows.Forms.Label();
            this.numericPrice = new System.Windows.Forms.NumericUpDown();
            this.labelDiscount = new System.Windows.Forms.Label();
            this.numericDiscount = new System.Windows.Forms.NumericUpDown();
            this.labelStock = new System.Windows.Forms.Label();
            this.numericStock = new System.Windows.Forms.NumericUpDown();
            this.labelDescription = new System.Windows.Forms.Label();
            this.textDescription = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStock)).BeginInit();
            this.SuspendLayout();
            //
            // pictureBoxPhoto
            //
            this.pictureBoxPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPhoto.Location = new System.Drawing.Point(20, 20);
            this.pictureBoxPhoto.Name = "pictureBoxPhoto";
            this.pictureBoxPhoto.Size = new System.Drawing.Size(300, 200);
            this.pictureBoxPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPhoto.TabStop = false;
            //
            // buttonChoosePhoto
            //
            this.buttonChoosePhoto.Location = new System.Drawing.Point(20, 226);
            this.buttonChoosePhoto.Name = "buttonChoosePhoto";
            this.buttonChoosePhoto.Size = new System.Drawing.Size(300, 32);
            this.buttonChoosePhoto.Text = "Выбрать изображение…";
            this.buttonChoosePhoto.Click += new System.EventHandler(this.buttonChoosePhoto_Click);
            //
            // labelArticle
            //
            this.labelArticle.AutoSize = true;
            this.labelArticle.Location = new System.Drawing.Point(360, 24);
            this.labelArticle.Name = "labelArticle";
            this.labelArticle.Text = "Артикул:";
            //
            // textArticle
            //
            this.textArticle.Location = new System.Drawing.Point(500, 21);
            this.textArticle.Name = "textArticle";
            this.textArticle.Size = new System.Drawing.Size(260, 25);
            this.textArticle.MaxLength = 20;
            //
            // labelName
            //
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(360, 58);
            this.labelName.Name = "labelName";
            this.labelName.Text = "Наименование:";
            //
            // textName
            //
            this.textName.Location = new System.Drawing.Point(500, 55);
            this.textName.Name = "textName";
            this.textName.Size = new System.Drawing.Size(260, 25);
            this.textName.MaxLength = 150;
            //
            // labelCategory
            //
            this.labelCategory.AutoSize = true;
            this.labelCategory.Location = new System.Drawing.Point(360, 92);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Text = "Категория:";
            //
            // comboCategory
            //
            this.comboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCategory.Location = new System.Drawing.Point(500, 89);
            this.comboCategory.Name = "comboCategory";
            this.comboCategory.Size = new System.Drawing.Size(260, 25);
            //
            // labelManufacturer
            //
            this.labelManufacturer.AutoSize = true;
            this.labelManufacturer.Location = new System.Drawing.Point(360, 126);
            this.labelManufacturer.Name = "labelManufacturer";
            this.labelManufacturer.Text = "Производитель:";
            //
            // comboManufacturer
            //
            this.comboManufacturer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboManufacturer.Location = new System.Drawing.Point(500, 123);
            this.comboManufacturer.Name = "comboManufacturer";
            this.comboManufacturer.Size = new System.Drawing.Size(260, 25);
            //
            // labelSupplier
            //
            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Location = new System.Drawing.Point(360, 160);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Text = "Поставщик:";
            //
            // comboSupplier
            //
            this.comboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSupplier.Location = new System.Drawing.Point(500, 157);
            this.comboSupplier.Name = "comboSupplier";
            this.comboSupplier.Size = new System.Drawing.Size(260, 25);
            //
            // labelUnit
            //
            this.labelUnit.AutoSize = true;
            this.labelUnit.Location = new System.Drawing.Point(360, 194);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Text = "Единица измерения:";
            //
            // comboUnit
            //
            this.comboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUnit.Location = new System.Drawing.Point(500, 191);
            this.comboUnit.Name = "comboUnit";
            this.comboUnit.Size = new System.Drawing.Size(260, 25);
            //
            // labelPrice
            //
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(360, 228);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Text = "Цена:";
            //
            // numericPrice
            //
            this.numericPrice.DecimalPlaces = 2;
            this.numericPrice.Location = new System.Drawing.Point(500, 225);
            this.numericPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericPrice.Name = "numericPrice";
            this.numericPrice.Size = new System.Drawing.Size(120, 25);
            //
            // labelDiscount
            //
            this.labelDiscount.AutoSize = true;
            this.labelDiscount.Location = new System.Drawing.Point(360, 262);
            this.labelDiscount.Name = "labelDiscount";
            this.labelDiscount.Text = "Скидка, %:";
            //
            // numericDiscount
            //
            this.numericDiscount.Location = new System.Drawing.Point(500, 259);
            this.numericDiscount.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericDiscount.Name = "numericDiscount";
            this.numericDiscount.Size = new System.Drawing.Size(120, 25);
            //
            // labelStock
            //
            this.labelStock.AutoSize = true;
            this.labelStock.Location = new System.Drawing.Point(360, 296);
            this.labelStock.Name = "labelStock";
            this.labelStock.Text = "Количество на складе:";
            //
            // numericStock
            //
            this.numericStock.Location = new System.Drawing.Point(500, 293);
            this.numericStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericStock.Name = "numericStock";
            this.numericStock.Size = new System.Drawing.Size(120, 25);
            //
            // labelDescription
            //
            this.labelDescription.AutoSize = true;
            this.labelDescription.Location = new System.Drawing.Point(20, 275);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Text = "Описание:";
            //
            // textDescription
            //
            this.textDescription.Location = new System.Drawing.Point(20, 298);
            this.textDescription.Multiline = true;
            this.textDescription.Name = "textDescription";
            this.textDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textDescription.Size = new System.Drawing.Size(300, 100);
            this.textDescription.MaxLength = 500;
            //
            // buttonSave
            //
            this.buttonSave.Location = new System.Drawing.Point(500, 360);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(125, 38);
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //
            // buttonCancel
            //
            this.buttonCancel.Location = new System.Drawing.Point(635, 360);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(125, 38);
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            //
            // ProductEditForm
            //
            this.AcceptButton = this.buttonSave;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(784, 421);
            this.Controls.Add(this.pictureBoxPhoto);
            this.Controls.Add(this.buttonChoosePhoto);
            this.Controls.Add(this.labelArticle);
            this.Controls.Add(this.textArticle);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.textName);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.comboCategory);
            this.Controls.Add(this.labelManufacturer);
            this.Controls.Add(this.comboManufacturer);
            this.Controls.Add(this.labelSupplier);
            this.Controls.Add(this.comboSupplier);
            this.Controls.Add(this.labelUnit);
            this.Controls.Add(this.comboUnit);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.numericPrice);
            this.Controls.Add(this.labelDiscount);
            this.Controls.Add(this.numericDiscount);
            this.Controls.Add(this.labelStock);
            this.Controls.Add(this.numericStock);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.textDescription);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductEditForm";
            this.Text = "Товар";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox pictureBoxPhoto;
        private System.Windows.Forms.Button buttonChoosePhoto;
        private System.Windows.Forms.Label labelArticle;
        private System.Windows.Forms.TextBox textArticle;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.ComboBox comboCategory;
        private System.Windows.Forms.Label labelManufacturer;
        private System.Windows.Forms.ComboBox comboManufacturer;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.ComboBox comboSupplier;
        private System.Windows.Forms.Label labelUnit;
        private System.Windows.Forms.ComboBox comboUnit;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.NumericUpDown numericPrice;
        private System.Windows.Forms.Label labelDiscount;
        private System.Windows.Forms.NumericUpDown numericDiscount;
        private System.Windows.Forms.Label labelStock;
        private System.Windows.Forms.NumericUpDown numericStock;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.TextBox textDescription;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
    }
}
