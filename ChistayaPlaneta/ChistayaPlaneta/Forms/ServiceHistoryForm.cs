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
using ChistayaPlaneta.Models;

namespace ChistayaPlaneta.Forms
{
    public partial class ServiceHistoryForm : Form
    {
        private Repository _repository;
        private DataGridView dgvServiceHistory;
        private int _partnerId;
        private string _partnerName;

        public ServiceHistoryForm(int partnerId, string partnerName)
        {
            _repository = new Repository();
            _partnerId = partnerId;
            _partnerName = partnerName;
            InitializeCustomComponents();
            ApplyStyles();
            LoadServiceHistory();
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = $"История услуг - {_partnerName}";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeCustomComponents()
        {
            // Основной контейнер с отступами
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15)
            };

            // Заголовок
            var lblTitle = new Label
            {
                Text = $"История оказанных услуг\nПартнер: {_partnerName}",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 206, 209),
                AutoSize = true,
                Location = new Point(20, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // DataGridView для истории услуг с отступами
            dgvServiceHistory = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(840, 300),
                Name = "dgvServiceHistory",
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(0, 206, 209),
                BorderStyle = BorderStyle.Fixed3D
            };
            StyleHelper.ApplyDataGridViewStyle(dgvServiceHistory);

            // Панель с кнопками
            var panel = new Panel
            {
                Location = new Point(20, 395),
                Size = new Size(840, 50)
            };

            var btnRefresh = new Button
            {
                Text = "Обновить",
                Location = new Point(10, 10),
                Size = new Size(120, 35),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadServiceHistory();

            var btnExport = new Button
            {
                Text = "Экспорт в Excel",
                Location = new Point(140, 10),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(0, 206, 209),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += (s, e) => ExportHelper.ExportToExcel(dgvServiceHistory, $"История_услуг_{_partnerName}");

            var btnCalculate = new Button
            {
                Text = "Расчет материалов",
                Location = new Point(300, 10),
                Size = new Size(180, 35),
                BackColor = Color.FromArgb(0, 206, 209),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Click += (s, e) => ShowMaterialCalculation();

            var btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(490, 10),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(224, 255, 255),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            panel.Controls.AddRange(new Control[] { btnRefresh, btnExport, btnCalculate, btnClose });

            mainPanel.Controls.AddRange(new Control[] { lblTitle, dgvServiceHistory, panel });
            this.Controls.Add(mainPanel);
        }

        private void LoadServiceHistory()
        {
            try
            {
                List<ServiceHistory> history;

                // Пробуем получить данные из БД, если нет - используем тестовые
                history = _repository.GetServiceHistoryByPartner(_partnerId);

                if (history.Count == 0)
                {
                    history = _repository.GetTestServiceHistory(_partnerId);
                }

                dgvServiceHistory.DataSource = history;

                // Настройка столбцов
                if (dgvServiceHistory.Columns.Count > 0)
                {
                    dgvServiceHistory.Columns["КодИстории"].Visible = false;
                    dgvServiceHistory.Columns["КодПартнера"].Visible = false;
                    dgvServiceHistory.Columns["КодУслуги"].Visible = false;

                    dgvServiceHistory.Columns["НаименованиеУслуги"].HeaderText = "Услуга";
                    dgvServiceHistory.Columns["Количество"].HeaderText = "Количество";
                    dgvServiceHistory.Columns["ДатаВыполнения"].HeaderText = "Дата выполнения";
                    dgvServiceHistory.Columns["Стоимость"].HeaderText = "Стоимость (руб)";
                    dgvServiceHistory.Columns["Статус"].HeaderText = "Статус";

                    // Форматирование
                    dgvServiceHistory.Columns["ДатаВыполнения"].DefaultCellStyle.Format = "dd.MM.yyyy";
                    dgvServiceHistory.Columns["Стоимость"].DefaultCellStyle.Format = "N2";

                    // Автоматическое изменение размера столбцов
                    dgvServiceHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории услуг: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowMaterialCalculation()
        {
            MaterialCalculator.TestCalculation();
        }
    }
}
