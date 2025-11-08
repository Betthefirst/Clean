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
    public partial class ServiceForm : Form
    {
        private Repository _repository;
        private DataGridView dgvServices;

        public ServiceForm()
        {
            _repository = new Repository();
            InitializeCustomComponents();
            ApplyStyles();
            LoadServicesData();
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = "Управление услугами";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeCustomComponents()
        {
            // Заголовок
            var lblTitle = new Label
            {
                Text = "Каталог услуг",
                Font = StyleHelper.HeaderFont,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // DataGridView для услуг
            dgvServices = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(740, 350),
                Name = "dgvServices"
            };
            StyleHelper.ApplyDataGridViewStyle(dgvServices);

            // Панель с кнопками
            var panel = new Panel
            {
                Location = new Point(20, 420),
                Size = new Size(740, 40)
            };

            var btnAdd = new Button
            {
                Text = "Добавить услугу",
                Location = new Point(10, 8),
                Size = new Size(120, 25)
            };
            StyleHelper.ApplyButtonStyle(btnAdd);
            btnAdd.Click += (s, e) => ShowAddServiceForm();

            var btnEdit = new Button
            {
                Text = "Редактировать",
                Location = new Point(140, 8),
                Size = new Size(100, 25)
            };
            StyleHelper.ApplyButtonStyle(btnEdit, false);

            var btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(250, 8),
                Size = new Size(80, 25)
            };
            StyleHelper.ApplyButtonStyle(btnDelete, false);

            panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });

            this.Controls.AddRange(new Control[] { lblTitle, dgvServices, panel });
        }

        private void LoadServicesData()
        {
            try
            {
                // Заглушка с тестовыми данными
                dgvServices.Columns.Clear();

                dgvServices.Columns.Add("Code", "Код услуги");
                dgvServices.Columns.Add("Name", "Наименование услуги");
                dgvServices.Columns.Add("Type", "Тип услуги");
                dgvServices.Columns.Add("Price", "Мин. стоимость");
                dgvServices.Columns.Add("Time", "Норма времени");
                dgvServices.Columns.Add("Workshop", "Цех");

                dgvServices.Rows.Add("СТИР-001", "Стирка белья", "Стирка", "500 руб", "60 мин", "1");
                dgvServices.Rows.Add("ХИМ-001", "Химчистка пальто", "Химчистка", "1200 руб", "120 мин", "2");
                dgvServices.Rows.Add("РЕМ-001", "Ремонт одежды", "Ремонт", "300 руб", "45 мин", "3");
                dgvServices.Rows.Add("СТИР-002", "Стирка куртки", "Стирка", "800 руб", "90 мин", "1");
                dgvServices.Rows.Add("ХИМ-002", "Химчистка костюма", "Химчистка", "1500 руб", "180 мин", "2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAddServiceForm()
        {
            MessageBox.Show("Форма добавления услуги будет реализована в следующей версии",
                          "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
