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
    public partial class PartnerForm : Form
    {
        private BusinessPartner _partner;
        private Repository _repository;
        private bool _isEditMode;

        private ComboBox cmbType;
        private TextBox txtName;
        private TextBox txtAddress;
        private TextBox txtINN;
        private TextBox txtDirector;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtLogo;

        public PartnerForm() : this(null) { }

        public PartnerForm(BusinessPartner partner)
        {
            _repository = new Repository();
            _partner = partner;
            _isEditMode = partner != null;

            InitializeCustomComponents();
            ApplyStyles();

            if (_isEditMode)
            {
                LoadPartnerData();
            }
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = _isEditMode ? "Редактирование партнера" : "Добавление партнера";
            this.Size = new Size(500, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void InitializeCustomComponents()
        {
            // Заголовок
            var lblTitle = new Label
            {
                Text = _isEditMode ? "Редактирование партнера" : "Добавление нового партнера",
                Font = StyleHelper.HeaderFont,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Тип партнера
            var lblType = new Label { Text = "Тип партнера*:", Location = new Point(20, 60), Size = new Size(150, 20) };
            cmbType = new ComboBox
            {
                Location = new Point(180, 60),
                Size = new Size(280, 20)
            };
            cmbType.Items.AddRange(new[] { "ИП", "ОАО", "ООО" });
            StyleHelper.ApplyComboBoxStyle(cmbType);

            // Юридическое наименование
            var lblName = new Label { Text = "Юридическое наименование*:", Location = new Point(20, 90), Size = new Size(150, 20) };
            txtName = new TextBox { Location = new Point(180, 90), Size = new Size(280, 20) };
            StyleHelper.ApplyTextBoxStyle(txtName);

            // Юридический адрес
            var lblAddress = new Label { Text = "Юридический адрес*:", Location = new Point(20, 120), Size = new Size(150, 20) };
            txtAddress = new TextBox { Location = new Point(180, 120), Size = new Size(280, 20) };
            StyleHelper.ApplyTextBoxStyle(txtAddress);

            // ИНН
            var lblINN = new Label { Text = "ИНН*:", Location = new Point(20, 150), Size = new Size(150, 20) };
            txtINN = new TextBox { Location = new Point(180, 150), Size = new Size(280, 20) };
            StyleHelper.ApplyTextBoxStyle(txtINN);

            // ФИО руководителя
            var lblDirector = new Label { Text = "ФИО руководителя*:", Location = new Point(20, 180), Size = new Size(150, 20) };
            txtDirector = new TextBox { Location = new Point(180, 180), Size = new Size(280, 20) };
            StyleHelper.ApplyTextBoxStyle(txtDirector);

            // Телефон
            var lblPhone = new Label { Text = "Телефон:", Location = new Point(20, 210), Size = new Size(150, 20) };
            txtPhone = new TextBox { Location = new Point(180, 210), Size = new Size(280, 20) };
            StyleHelper.ApplyTextBoxStyle(txtPhone);

            // Электронная почта
            var lblEmail = new Label { Text = "Электронная почта:", Location = new Point(20, 240), Size = new Size(150, 20) };
            txtEmail = new TextBox { Location = new Point(180, 240), Size = new Size(280, 20) };
            StyleHelper.ApplyTextBoxStyle(txtEmail);

            // Логотип
            var lblLogo = new Label { Text = "Путь к логотипу:", Location = new Point(20, 270), Size = new Size(150, 20) };
            txtLogo = new TextBox { Location = new Point(180, 270), Size = new Size(200, 20), ReadOnly = true };
            StyleHelper.ApplyTextBoxStyle(txtLogo);
            var btnBrowse = new Button
            {
                Text = "Обзор",
                Location = new Point(390, 270),
                Size = new Size(70, 20)
            };
            StyleHelper.ApplyButtonStyle(btnBrowse, false);
            btnBrowse.Click += (s, e) => BrowseLogo();

            // Кнопки
            var btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(150, 320),
                Size = new Size(100, 30),
                DialogResult = DialogResult.OK
            };
            StyleHelper.ApplyButtonStyle(btnSave);
            btnSave.Click += (s, e) => SavePartner();

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(260, 320),
                Size = new Size(100, 30),
                DialogResult = DialogResult.Cancel
            };
            StyleHelper.ApplyButtonStyle(btnCancel, false);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblType, cmbType, lblName, txtName, lblAddress, txtAddress,
                lblINN, txtINN, lblDirector, txtDirector, lblPhone, txtPhone,
                lblEmail, txtEmail, lblLogo, txtLogo, btnBrowse, btnSave, btnCancel
            });

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void LoadPartnerData()
        {
            cmbType.Text = _partner.ТипПартнера;
            txtName.Text = _partner.ЮридическоеНаименование;
            txtAddress.Text = _partner.ЮридическийАдрес;
            txtINN.Text = _partner.ИНН;
            txtDirector.Text = _partner.ФИОРуководителя;
            txtPhone.Text = _partner.Телефон;
            txtEmail.Text = _partner.ЭлектроннаяПочта;
            txtLogo.Text = _partner.ПутьКЛоготипу;
        }

        private void BrowseLogo()
        {
            var filePath = ImageHelper.SelectImageFile();
            if (!string.IsNullOrEmpty(filePath))
            {
                txtLogo.Text = filePath;
            }
        }

        private void SavePartner()
        {
            // Валидация
            if (!ValidationHelper.ValidateRequiredField(cmbType, "Тип партнера")) return;
            if (!ValidationHelper.ValidateRequiredField(txtName, "Юридическое наименование")) return;
            if (!ValidationHelper.ValidateRequiredField(txtAddress, "Юридический адрес")) return;
            if (!ValidationHelper.ValidateRequiredField(txtINN, "ИНН")) return;
            if (!ValidationHelper.ValidateRequiredField(txtDirector, "ФИО руководителя")) return;

            if (!ValidationHelper.ValidateINN(txtINN.Text))
            {
                MessageBox.Show("ИНН должен содержать 10 или 12 цифр", "Ошибка валидации",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtINN.Focus();
                return;
            }

            if (!string.IsNullOrEmpty(txtEmail.Text) && !ValidationHelper.ValidateEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес", "Ошибка валидации",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (!string.IsNullOrEmpty(txtPhone.Text) && !ValidationHelper.ValidatePhone(txtPhone.Text))
            {
                MessageBox.Show("Введите корректный номер телефона", "Ошибка валидации",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            var partner = new BusinessPartner
            {
                ТипПартнера = cmbType.Text,
                ЮридическоеНаименование = txtName.Text,
                ЮридическийАдрес = txtAddress.Text,
                ИНН = txtINN.Text,
                ФИОРуководителя = txtDirector.Text,
                Телефон = txtPhone.Text,
                ЭлектроннаяПочта = txtEmail.Text,
                ПутьКЛоготипу = txtLogo.Text
            };

            if (_isEditMode)
            {
                partner.КодПартнера = _partner.КодПартнера;
            }

            try
            {
                bool success;
                if (_isEditMode)
                {
                    success = _repository.UpdatePartner(partner);
                }
                else
                {
                    success = _repository.AddPartner(partner);
                }

                if (success)
                {
                    MessageBox.Show(_isEditMode ? "Партнер успешно обновлен" : "Партнер успешно добавлен",
                                  "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
