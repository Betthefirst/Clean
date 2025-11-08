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
    public partial class MainForm : Form
    {
        private Repository _repository;
        private TabControl mainTabControl;
        private DataGridView dgvPartners;
        private DataGridView dgvOrders;

        public MainForm()
        {
            _repository = new Repository();
            InitializeCustomComponents();
            ApplyStyles();
            LoadData();
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = $"Чистая Планета - Главная ({CurrentUser.FullName} - {CurrentUser.Position})";
            this.Size = new Size(1200, 700);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            try
            {
                this.Icon = new Icon("Resources/Images/mumu.png");
            }
            catch
            {
                // Иконка не обязательна
            }
        }

        private void InitializeCustomComponents()
        {
            CreateMainMenu();
            CreateToolStrip();
            CreateMainTabControl();
        }

        private void CreateMainMenu()
        {
            var menuStrip = new MenuStrip();

            // Оставляем только меню "Отчеты" в главном меню
            var reportMenu = new ToolStripMenuItem("Отчеты");
            var exportItem = new ToolStripMenuItem("Экспорт данных");
            exportItem.Click += (s, e) => ExportHelper.ExportToExcel(dgvPartners);
            reportMenu.DropDownItems.Add(exportItem);
            menuStrip.Items.Add(reportMenu);

            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }
        private void Logout()
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?",
                                       "Подтверждение выхода",
                                       MessageBoxButtons.YesNo,
                                       MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Очищаем данные текущего пользователя
                CurrentUser.Clear();

                // Закрываем главную форму
                this.Hide();

                // Показываем форму авторизации
                var loginForm = new LoginForm();
                loginForm.Closed += (s, e) => this.Close();
                loginForm.Show();
            }
        }

        private void CreateToolStrip()
        {
            var toolStrip = new ToolStrip();

            // Кнопка обновления
            var btnRefresh = new ToolStripButton("Обновить");
            btnRefresh.Click += (s, e) => LoadData();
            toolStrip.Items.Add(btnRefresh);

            // Разделитель
            toolStrip.Items.Add(new ToolStripSeparator());

            // Информация о пользователе
            var userInfo = new ToolStripLabel($"Пользователь: {CurrentUser.FullName} ({CurrentUser.Position})");
            toolStrip.Items.Add(userInfo);

            // Разделитель
            toolStrip.Items.Add(new ToolStripSeparator());

            var btnLogout = new ToolStripButton("Выход из системы");
            btnLogout.Click += (s, e) => Logout();
            toolStrip.Items.Add(btnLogout);

            this.Controls.Add(toolStrip);
        }

        private void CreateMainTabControl()
        {
            mainTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Location = new Point(0, 70),
                Size = new Size(1200, 650),
                Padding = new Point(15, 10)
            };

            CreatePartnersTab();
            CreateOrdersTab();
            CreateServicesTab();
            CreateMaterialsTab();
            CreateEmployeesTab();

            this.Controls.Add(mainTabControl);
        }

        private void CreatePartnersTab()
        {
            var tab = new TabPage("Партнеры");

            dgvPartners = new DataGridView
            {
                Dock = DockStyle.Fill,
                Name = "dgvPartners",
                Margin = new Padding(10, 5, 10, 10)
            };
            StyleHelper.ApplyDataGridViewStyle(dgvPartners);

            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                Padding = new Padding(15, 10, 15, 10)
            };

            var btnAdd = new Button
            {
                Text = "Добавить партнера",
                Location = new Point(10, 8),
                Size = new Size(120, 25)
            };
            StyleHelper.ApplyButtonStyle(btnAdd);
            btnAdd.Click += (s, e) => ShowPartnerForm();

            var btnEdit = new Button
            {
                Text = "Редактировать",
                Location = new Point(140, 8),
                Size = new Size(100, 25)
            };
            StyleHelper.ApplyButtonStyle(btnEdit, false);
            btnEdit.Click += (s, e) => EditPartner();

            var btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(250, 8),
                Size = new Size(80, 25)
            };
            StyleHelper.ApplyButtonStyle(btnDelete, false);
            btnDelete.Click += (s, e) => DeletePartner();

            panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            tab.Controls.AddRange(new Control[] { dgvPartners, panel });
            mainTabControl.Controls.Add(tab);

            var btnServiceHistory = new Button
            {
                Text = "История услуг",
                Location = new Point(340, 8),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(0, 206, 209),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnServiceHistory.FlatAppearance.BorderSize = 0;
            btnServiceHistory.Click += (s, e) => ShowServiceHistory();

            // Добавляем все кнопки в панель
            panel.Controls.AddRange(new Control[] {
    btnAdd,
    btnEdit,
    btnDelete,
    btnServiceHistory  // Теперь эта кнопка действительно добавляется
});

            // Добавляем элементы на вкладку
            tab.Controls.AddRange(new Control[] {
    dgvPartners,
    panel
});
        }

        private void ShowServiceHistory()
        {
            if (dgvPartners.SelectedRows.Count > 0)
            {
                var partner = (BusinessPartner)dgvPartners.SelectedRows[0].DataBoundItem;
                var historyForm = new ServiceHistoryForm(partner.КодПартнера, partner.ЮридическоеНаименование);
                historyForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите партнера для просмотра истории услуг", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CreateOrdersTab()
        {
            var tab = new TabPage("Заказы");

            dgvOrders = new DataGridView
            {
                Dock = DockStyle.Fill,
                Name = "dgvOrders"
            };
            StyleHelper.ApplyDataGridViewStyle(dgvOrders);

            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40
            };

            var btnAddOrder = new Button
            {
                Text = "Создать заказ",
                Location = new Point(10, 8),
                Size = new Size(100, 25)
            };
            StyleHelper.ApplyButtonStyle(btnAddOrder);
            btnAddOrder.Click += (s, e) => ShowOrderForm();

            panel.Controls.Add(btnAddOrder);
            tab.Controls.AddRange(new Control[] { dgvOrders, panel });
            mainTabControl.Controls.Add(tab);
        }

        private void CreateServicesTab()
        {
            var tab = new TabPage("Услуги");
            var label = new Label
            {
                Text = "Управление услугами",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = StyleHelper.HeaderFont
            };
            tab.Controls.Add(label);
            mainTabControl.Controls.Add(tab);
        }

        private void CreateMaterialsTab()
        {
            var tab = new TabPage("Материалы");
            var label = new Label
            {
                Text = "Управление материалами",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = StyleHelper.HeaderFont
            };
            tab.Controls.Add(label);
            mainTabControl.Controls.Add(tab);
        }

        private void CreateEmployeesTab()
        {
            var tab = new TabPage("Сотрудники");
            var label = new Label
            {
                Text = "Управление сотрудниками",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = StyleHelper.HeaderFont
            };
            tab.Controls.Add(label);
            mainTabControl.Controls.Add(tab);
        }

        private void LoadData()
        {
            try
            {
                var partners = _repository.GetAllPartners();
                var orders = _repository.GetAllOrders();

                dgvPartners.DataSource = partners;
                dgvOrders.DataSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowPartnerForm()
        {
            var partnerForm = new PartnerForm();
            if (partnerForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void ShowOrderForm()
        {
            var orderForm = new OrderForm();
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void EditPartner()
        {
            if (dgvPartners.SelectedRows.Count > 0)
            {
                var partner = (BusinessPartner)dgvPartners.SelectedRows[0].DataBoundItem;
                var partnerForm = new PartnerForm(partner);
                if (partnerForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера для редактирования", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeletePartner()
        {
            if (dgvPartners.SelectedRows.Count > 0)
            {
                var partner = (BusinessPartner)dgvPartners.SelectedRows[0].DataBoundItem;
                var result = MessageBox.Show($"Вы уверены, что хотите удалить партнера '{partner.ЮридическоеНаименование}'?",
                                           "Подтверждение удаления",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (_repository.DeletePartner(partner.КодПартнера))
                        {
                            MessageBox.Show("Партнер успешно удален", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера для удаления", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
