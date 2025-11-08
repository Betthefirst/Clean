using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChistayaPlaneta.Helpers;
using ChistayaPlaneta.Data;

namespace ChistayaPlaneta.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Repository _repository;

        public LoginForm()
        {
            _repository = new Repository();
            InitializeCustomComponents();
            ApplyStyles();
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = "Чистая Планета - Авторизация";
            this.Size = new Size(400, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeCustomComponents()
        {
            // Основной контейнер для центрирования
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // Логотип
            var logoPictureBox = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(120, 120),
                Location = new Point(140, 10)
            };

            try
            {
                string fullPath = @"C:\Полный\Путь\К\Проекту\ChistayaPlaneta\Resources\Images\mumu.png";
                if (System.IO.File.Exists(fullPath))
                {
                    logoPictureBox.Image = Image.FromFile(fullPath);
                }
                else
                {
                    CreateFallbackLogo(logoPictureBox);
                }
            }
            catch
            {
                CreateFallbackLogo(logoPictureBox);
            }

            // Заголовок
            var lblTitle = new Label
            {
                Text = "Чистая Планета",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                AutoSize = true,
                Location = new Point(120, 140),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Поле логина
            var lblLogin = new Label
            {
                Text = "Логин (Email/Телефон):",
                Location = new Point(50, 180),
                Size = new Size(150, 20),
                Font = new Font("Arial", 9)
            };
            txtLogin = new TextBox
            {
                Location = new Point(50, 200),
                Size = new Size(300, 25),
                Font = new Font("Arial", 10)
            };
            StyleHelper.ApplyTextBoxStyle(txtLogin);

            // Поле пароля
            var lblPassword = new Label
            {
                Text = "Пароль (Код сотрудника):",
                Location = new Point(50, 235),
                Size = new Size(180, 20),
                Font = new Font("Arial", 9)
            };
            txtPassword = new TextBox
            {
                Location = new Point(50, 260),
                Size = new Size(300, 25),
                UseSystemPasswordChar = true,
                Font = new Font("Arial", 10)
            };
            StyleHelper.ApplyTextBoxStyle(txtPassword);

            // Кнопка входа
            var btnLogin = new Button
            {
                Text = "Войти",
                Location = new Point(150, 300),
                Size = new Size(100, 35),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            StyleHelper.ApplyButtonStyle(btnLogin);
            btnLogin.Click += (s, e) => Authenticate();

            // Добавление элементов на панель
            mainPanel.Controls.AddRange(new Control[]
            {
                logoPictureBox, lblTitle, lblLogin, txtLogin,
                lblPassword, txtPassword, btnLogin
            });

            this.Controls.Add(mainPanel);
            this.AcceptButton = btnLogin;
        }
        private void CreateFallbackLogo(PictureBox pictureBox)
        {
            var bitmap = new Bitmap(120, 120);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.LightGreen);
                g.FillEllipse(new SolidBrush(Color.DarkGreen), 10, 10, 100, 100);
                g.DrawString("ЧП", new Font("Arial", 24, FontStyle.Bold),
                           new SolidBrush(Color.White), 30, 40);
            }
            pictureBox.Image = bitmap;
        }
        private void Authenticate()
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка авторизации",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Аутентификация по email/телефону и коду сотрудника
                var employee = _repository.AuthenticateEmployee(txtLogin.Text, txtPassword.Text);

                if (employee != null)
                {
                    // Сохраняем информацию о текущем пользователе
                    CurrentUser.EmployeeId = employee.КодСотрудника.ToString();
                    CurrentUser.FullName = employee.ФИО;
                    CurrentUser.Position = employee.НазваниеДолжности ?? "Сотрудник";

                    this.Hide();
                    var mainForm = new MainForm();
                    mainForm.Closed += (s, e) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
