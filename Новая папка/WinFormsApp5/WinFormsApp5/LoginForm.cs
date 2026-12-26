using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public class LoginForm : Form
    {
        TextBox txtLogin, txtPassword;
        Label lblStatus;

        public LoginForm()
        {
            Text = "Вход в систему — Учёт склада";
            Width = 400; Height = 280;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Учёт складских запасов",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Left = 20,
                Top = 15,
                Width = 350
            };

            Label lbl1 = new Label { Text = "Логин:", Left = 20, Top = 70, Width = 80 };
            txtLogin = new TextBox { Left = 110, Top = 67, Width = 240, Text = "admin" };

            Label lbl2 = new Label { Text = "Пароль:", Left = 20, Top = 105, Width = 80 };
            txtPassword = new TextBox { Left = 110, Top = 102, Width = 240, PasswordChar = '*', Text = "admin123" };

            Button btnLogin = new Button { Text = "Войти", Left = 110, Top = 145, Width = 110 };
            btnLogin.Click += BtnLogin_Click;

            Button btnExit = new Button { Text = "Выход", Left = 240, Top = 145, Width = 110 };
            btnExit.Click += (s, e) => Close();

            lblStatus = new Label { Left = 20, Top = 200, Width = 350, ForeColor = Color.Firebrick };

            Controls.AddRange(new Control[]
            {
                lblTitle, lbl1, txtLogin, lbl2, txtPassword, btnLogin, btnExit, lblStatus
            });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text;

            if (login == "" || pass == "")
            {
                lblStatus.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                var user = Db.Authenticate(login, pass);
                if (user == null)
                {
                    lblStatus.Text = "Неверный логин или пароль";
                    Db.WriteLog(null, login, "WARN", "LOGIN_FAIL", "Неверный логин/пароль");
                    return;
                }

                Db.WriteLog(user.Id, user.Username, "INFO", "LOGIN", $"Роль: {user.Role}");

                Hide();
                var main = new Form1();
                main.SetUser(user);
                main.FormClosed += (s, args) => Close();
                main.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}