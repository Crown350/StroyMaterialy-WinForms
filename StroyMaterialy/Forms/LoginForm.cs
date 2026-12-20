using System;
using System.Windows.Forms;
using StroyMaterialy.Data;
using StroyMaterialy.Models;

namespace StroyMaterialy.Forms
{
    /// <summary>
    /// Окно входа (Модуль 2). Позволяет авторизоваться по логину и паролю
    /// либо перейти к просмотру товаров в роли гостя.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AppTheme.Apply(this);
            AppTheme.StyleAccentButton(buttonLogin);
            AppTheme.StyleSecondaryButton(buttonGuest);
            labelTitle.Font = AppTheme.BaseFont(14f, System.Drawing.FontStyle.Bold);
            labelTitle.ForeColor = AppTheme.Accent;
            pictureLogo.Image = AppTheme.LoadLogo();
            FormClosed += (s, e) =>
            {
                if (pictureLogo.Image != null)
                {
                    pictureLogo.Image.Dispose();
                    pictureLogo.Image = null;
                }
            };
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            labelError.Text = string.Empty;

            string login = textLogin.Text.Trim();
            string password = textPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                labelError.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                User user = UserRepository.Authenticate(login, password);
                if (user == null)
                {
                    labelError.Text = "Неверный логин или пароль.";
                    textPassword.Clear();
                    textPassword.Focus();
                    return;
                }

                OpenProductList(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.\n\n" + ex.Message,
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonGuest_Click(object sender, EventArgs e)
        {
            OpenProductList(User.Guest());
        }

        private void OpenProductList(User user)
        {
            // Скрываем окно входа и открываем список товаров.
            Hide();
            using (var listForm = new ProductListForm(user))
            {
                listForm.ShowDialog(this);
            }
            // После выхода возвращаемся к окну входа с очищенными полями.
            textLogin.Clear();
            textPassword.Clear();
            labelError.Text = string.Empty;
            Show();
            textLogin.Focus();
        }

        private void checkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            textPassword.UseSystemPasswordChar = !checkShowPassword.Checked;
        }
    }
}
