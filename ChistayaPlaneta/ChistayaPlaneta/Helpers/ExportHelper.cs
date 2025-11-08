using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.Windows.Forms;
using ChistayaPlaneta.Models;
using System.Drawing;

namespace ChistayaPlaneta.Helpers
{
    internal class ExportHelper
    {
        public static void ExportToExcel(DataGridView dataGridView, string fileName = null)
        {
            try
            {
                if (dataGridView.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта", "Информация",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = $"Export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                }

                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Excel Files|*.xlsx";
                    saveDialog.FileName = fileName;

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Здесь можно использовать ClosedXML для экспорта в Excel
                        // Временно сохраняем как CSV
                        ExportToCsv(dataGridView, saveDialog.FileName.Replace(".xlsx", ".csv"));
                        MessageBox.Show("Данные успешно экспортированы", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ExportToCsv(DataGridView dataGridView, string filePath)
        {
            using (var writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                // Заголовки
                var headers = new System.Text.StringBuilder();
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    headers.Append(column.HeaderText + ";");
                }
                writer.WriteLine(headers.ToString().TrimEnd(';'));

                // Данные
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var rowData = new System.Text.StringBuilder();
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            rowData.Append(cell.Value?.ToString() + ";");
                        }
                        writer.WriteLine(rowData.ToString().TrimEnd(';'));
                    }
                }
            }
        }

        public static void PrintDataGridView(DataGridView dataGridView, string title = "Отчет")
        {
            try
            {
                var printDialog = new PrintDialog();
                var printDocument = new System.Drawing.Printing.PrintDocument();

                printDocument.PrintPage += (sender, e) =>
                {
                    // Логика печати данных
                    e.Graphics.DrawString(title, new Font("Arial", 14, FontStyle.Bold),
                                        Brushes.Black, new PointF(100, 100));
                    // Дополнительная логика печати...
                };

                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при печати: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
