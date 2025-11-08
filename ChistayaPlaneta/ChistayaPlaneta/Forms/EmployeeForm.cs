using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChistayaPlaneta.Data;
using ChistayaPlaneta.Helpers;

namespace ChistayaPlaneta.Forms
{
    public partial class EmployeeForm : Form
    {
        private Repository _repository;
        private DataGridView dgvEmployees;

        public EmployeeForm()
        {
            _repository = new Repository();
            InitializeCustomComponents();
            ApplyStyles();
            LoadEmployeesData();
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = "Управление сотрудниками";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeCustomComponents()
        {
            // Заголовок
            var lblTitle = new Label
            {
                Text = "Штат сотрудников",
                Font = StyleHelper.HeaderFont,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // DataGridView для сотрудников
            dgvEmployees = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(840, 350),
                Name = "dgvEmployees"
            };
            StyleHelper.ApplyDataGridViewStyle(dgvEmployees);

            // Панель с кнопками
            var panel = new Panel
            {
                Location = new Point(20, 420),
                Size = new Size(840, 40)
            };

            var btnAdd = new Button
            {
                Text = "Добавить сотрудника",
                Location = new Point(10, 8),
                Size = new Size(140, 25)
            };
            StyleHelper.ApplyButtonStyle(btnAdd);
            btnAdd.Click += (s, e) => ShowAddEmployeeForm();

            var btnEdit = new Button
            {
                Text = "Редактировать",
                Location = new Point(160, 8),
                Size = new Size(100, 25)
            };
            StyleHelper.ApplyButtonStyle(btnEdit, false);

            var btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(270, 8),
                Size = new Size(80, 25)
            };
            StyleHelper.ApplyButtonStyle(btnDelete, false);

            var btnExport = new Button
            {
                Text = "Экспорт",
                Location = new Point(360, 8),
                Size = new Size(80, 25)
            };
            StyleHelper.ApplyButtonStyle(btnExport, false);
            btnExport.Click += (s, e) => ExportHelper.ExportToExcel(dgvEmployees, "Сотрудники");

            panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnExport });

            this.Controls.AddRange(new Control[] { lblTitle, dgvEmployees, panel });
        }

        private void LoadEmployeesData()
        {
            try
            {
                // Заглушка с тестовыми данными
                dgvEmployees.Columns.Clear();

                dgvEmployees.Columns.Add("FIO", "ФИО");
                dgvEmployees.Columns.Add("Position", "Должность");
                dgvEmployees.Columns.Add("BirthDate", "Дата рождения");
                dgvEmployees.Columns.Add("Phone", "Телефон");
                dgvEmployees.Columns.Add("Email", "Email");
                dgvEmployees.Columns.Add("Status", "Статус");

                dgvEmployees.Rows.Add("Иванов Иван Иванович", "Менеджер", "15.05.1985", "+7-999-123-45-67", "ivanov@cleanplanet.ru", "Активен");
                dgvEmployees.Rows.Add("Петрова Анна Сергеевна", "Оператор", "22.08.1990", "+7-999-765-43-21", "petrova@cleanplanet.ru", "Активен");
                dgvEmployees.Rows.Add("Сидоров Петр Васильевич", "Технолог", "10.12.1978", "+7-999-555-44-33", "sidorov@cleanplanet.ru", "Активен");
                dgvEmployees.Rows.Add("Козлова Мария Игоревна", "Бухгалтер", "03.03.1982", "+7-999-222-11-00", "kozlova@cleanplanet.ru", "Активен");
                dgvEmployees.Rows.Add("Николаев Алексей Дмитриевич", "Кладовщик", "18.07.1995", "+7-999-888-77-66", "nikolaev@cleanplanet.ru", "В отпуске");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAddEmployeeForm()
        {
            MessageBox.Show("Форма добавления сотрудника будет реализована в следующей версии",
                          "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
