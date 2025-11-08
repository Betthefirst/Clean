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
using ChistayaPlaneta.Models;


namespace ChistayaPlaneta.Forms
{
    public partial class OrderForm : Form
    {
        private Repository _repository;
        private ComboBox cmbPartner;
        private ComboBox cmbStatus;

        public OrderForm()
        {
            _repository = new Repository();
            InitializeCustomComponents();
            ApplyStyles();
            LoadComboBoxData();
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = "Создание заказа";
            this.Size = new Size(600, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void InitializeCustomComponents()
        {
            var lblTitle = new Label
            {
                Text = "Создание нового заказа",
                Font = StyleHelper.HeaderFont,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Партнер
            var lblPartner = new Label { Text = "Партнер*:", Location = new Point(20, 60), Size = new Size(150, 20) };
            cmbPartner = new ComboBox { Location = new Point(180, 60), Size = new Size(380, 20) };
            StyleHelper.ApplyComboBoxStyle(cmbPartner);

            // Статус заказа
            var lblStatus = new Label { Text = "Статус заказа*:", Location = new Point(20, 90), Size = new Size(150, 20) };
            cmbStatus = new ComboBox { Location = new Point(180, 90), Size = new Size(200, 20) };
            cmbStatus.Items.AddRange(new[] { "Создан", "В работе", "Выполнен", "Отменен" });
            StyleHelper.ApplyComboBoxStyle(cmbStatus);

            // Кнопки
            var btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(200, 400),
                Size = new Size(100, 30)
            };
            StyleHelper.ApplyButtonStyle(btnSave);
            btnSave.Click += (s, e) => SaveOrder();

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(310, 400),
                Size = new Size(100, 30)
            };
            StyleHelper.ApplyButtonStyle(btnCancel, false);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblPartner, cmbPartner, lblStatus, cmbStatus,
                btnSave, btnCancel
            });
        }

        private void LoadComboBoxData()
        {
            try
            {
                var partners = _repository.GetAllPartners();

                cmbPartner.DisplayMember = "ЮридическоеНаименование";
                cmbPartner.ValueMember = "КодПартнера";
                cmbPartner.DataSource = partners;

                cmbStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveOrder()
        {
            MessageBox.Show("Функциональность сохранения заказа будет реализована в следующей версии",
                          "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
