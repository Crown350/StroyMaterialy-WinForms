namespace StroyMaterialy.Forms
{
    partial class LoginForm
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
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelLogin = new System.Windows.Forms.Label();
            this.textLogin = new System.Windows.Forms.TextBox();
            this.labelPassword = new System.Windows.Forms.Label();
            this.textPassword = new System.Windows.Forms.TextBox();
            this.buttonLogin = new System.Windows.Forms.Button();
            this.buttonGuest = new System.Windows.Forms.Button();
            this.labelError = new System.Windows.Forms.Label();
            this.checkShowPassword = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            this.SuspendLayout();
            //
            // pictureLogo
            //
            this.pictureLogo.Location = new System.Drawing.Point(120, 20);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Size = new System.Drawing.Size(160, 90);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLogo.TabStop = false;
            //
            // labelTitle
            //
            this.labelTitle.Location = new System.Drawing.Point(30, 120);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(340, 30);
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTitle.Text = "ООО «СтройМатериалы»";
            //
            // labelLogin
            //
            this.labelLogin.AutoSize = true;
            this.labelLogin.Location = new System.Drawing.Point(30, 165);
            this.labelLogin.Name = "labelLogin";
            this.labelLogin.Text = "Логин:";
            //
            // textLogin
            //
            this.textLogin.Location = new System.Drawing.Point(120, 162);
            this.textLogin.Name = "textLogin";
            this.textLogin.Size = new System.Drawing.Size(250, 25);
            //
            // labelPassword
            //
            this.labelPassword.AutoSize = true;
            this.labelPassword.Location = new System.Drawing.Point(30, 200);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Text = "Пароль:";
            //
            // textPassword
            //
            this.textPassword.Location = new System.Drawing.Point(120, 197);
            this.textPassword.Name = "textPassword";
            this.textPassword.Size = new System.Drawing.Size(250, 25);
            this.textPassword.UseSystemPasswordChar = true;
            //
            // checkShowPassword
            //
            this.checkShowPassword.AutoSize = true;
            this.checkShowPassword.Location = new System.Drawing.Point(120, 228);
            this.checkShowPassword.Name = "checkShowPassword";
            this.checkShowPassword.Text = "Показать пароль";
            this.checkShowPassword.CheckedChanged += new System.EventHandler(this.checkShowPassword_CheckedChanged);
            //
            // labelError
            //
            this.labelError.ForeColor = System.Drawing.Color.Red;
            this.labelError.Location = new System.Drawing.Point(30, 255);
            this.labelError.Name = "labelError";
            this.labelError.Size = new System.Drawing.Size(340, 30);
            this.labelError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // buttonLogin
            //
            this.buttonLogin.Location = new System.Drawing.Point(120, 295);
            this.buttonLogin.Name = "buttonLogin";
            this.buttonLogin.Size = new System.Drawing.Size(250, 38);
            this.buttonLogin.Text = "Войти";
            this.buttonLogin.Click += new System.EventHandler(this.buttonLogin_Click);
            //
            // buttonGuest
            //
            this.buttonGuest.Location = new System.Drawing.Point(120, 340);
            this.buttonGuest.Name = "buttonGuest";
            this.buttonGuest.Size = new System.Drawing.Size(250, 34);
            this.buttonGuest.Text = "Войти как гость";
            this.buttonGuest.Click += new System.EventHandler(this.buttonGuest_Click);
            //
            // LoginForm
            //
            this.AcceptButton = this.buttonLogin;
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.pictureLogo);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.labelLogin);
            this.Controls.Add(this.textLogin);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.textPassword);
            this.Controls.Add(this.checkShowPassword);
            this.Controls.Add(this.labelError);
            this.Controls.Add(this.buttonLogin);
            this.Controls.Add(this.buttonGuest);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.Text = "Вход в систему — СтройМатериалы";
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelLogin;
        private System.Windows.Forms.TextBox textLogin;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.Button buttonLogin;
        private System.Windows.Forms.Button buttonGuest;
        private System.Windows.Forms.Label labelError;
        private System.Windows.Forms.CheckBox checkShowPassword;
    }
}
