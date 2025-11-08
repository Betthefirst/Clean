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
    public partial class MaterialForm : Form
    {
        private Repository _repository;
        private DataGridView dgvMaterials;

        public MaterialForm()
        {
            _repository = new Repository();
            InitializeCustomComponents();
            ApplyStyles();
            LoadMaterialsData();
        }

        private void ApplyStyles()
        {
            StyleHelper.ApplyFormStyle(this);
            this.Text = "Управление материалами";
            this.Size = new Size(1000, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeCustomComponents()
        {
            // Заголовок
            var lblTitle = new Label
            {
                Text = "Склад материалов",
                Font = StyleHelper.HeaderFont,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // DataGridView для материалов
            dgvMaterials = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(940, 350),
                Name = "dgvMaterials"
            };
            StyleHelper.ApplyDataGridViewStyle(dgvMaterials);

            // Панель с кнопками
            var panel = new Panel
            {
                Location = new Point(20, 420),
                Size = new Size(940, 40)
            };

            var btnAdd = new Button
            {
                Text = "Добавить материал",
                Location = new Point(10, 8),
                Size = new Size(140, 25)
            };
            StyleHelper.ApplyButtonStyle(btnAdd);
            btnAdd.Click += (s, e) => ShowAddMaterialForm();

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

            var btnLowStock = new Button
            {
                Text = "Низкий запас",
                Location = new Point(360, 8),
                Size = new Size(100, 25)
            };
            StyleHelper.ApplyButtonStyle(btnLowStock, false);
            btnLowStock.Click += (s, e) => ShowLowStockMaterials();

            var btnExport = new Button
            {
                Text = "Экспорт",
                Location = new Point(470, 8),
                Size = new Size(80, 25)
            };
            StyleHelper.ApplyButtonStyle(btnExport, false);
            btnExport.Click += (s, e) => ExportHelper.ExportToExcel(dgvMaterials, "Материалы");

            panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnLowStock, btnExport });

            this.Controls.AddRange(new Control[] { lblTitle, dgvMaterials, panel });
        }

        private void LoadMaterialsData()
        {
            try
            {
                // Заглушка с тестовыми данными
                dgvMaterials.Columns.Clear();

                dgvMaterials.Columns.Add("Name", "Наименование материала");
                dgvMaterials.Columns.Add("Type", "Тип материала");
                dgvMaterials.Columns.Add("Supplier", "Поставщик");
                dgvMaterials.Columns.Add("Balance", "Текущий остаток");
                dgvMaterials.Columns.Add("Unit", "Ед. изм.");
                dgvMaterials.Columns.Add("MinStock", "Мин. запас");
                dgvMaterials.Columns.Add("Cost", "Себестоимость");
                dgvMaterials.Columns.Add("Status", "Статус");

                dgvMaterials.Rows.Add("Стиральный порошок", "Моющее средство", "ООО ХимСнаб", "150.5", "кг", "50", "250 руб/кг", "В норме");
                dgvMaterials.Rows.Add("Отбеливатель", "Моющее средство", "ООО ХимСнаб", "25.2", "л", "30", "180 руб/л", "Низкий запас");
                dgvMaterials.Rows.Add("Кондиционер для белья", "Моющее средство", "ООО ХимСнаб", "75.8", "л", "40", "220 руб/л", "В норме");
                dgvMaterials.Rows.Add("Пакеты для одежды", "Упаковка", "ООО УпаковкаПро", "1000", "шт", "500", "5 руб/шт", "В норме");
                dgvMaterials.Rows.Add("Вешалки пластиковые", "Аксессуары", "ООО ТоргСервис", "250", "шт", "100", "15 руб/шт", "В норме");
                dgvMaterials.Rows.Add("Пятновыводитель", "Моющее средство", "ООО ХимСнаб", "8.5", "л", "20", "300 руб/л", "Критический запас");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAddMaterialForm()
        {
            MessageBox.Show("Форма добавления материала будет реализована в следующей версии",
                          "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowLowStockMaterials()
        {
            MessageBox.Show("Фильтр по низкому запасу будет реализован в следующей версии",
                          "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
