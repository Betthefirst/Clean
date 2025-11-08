using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace ChistayaPlaneta.Helpers
{
    public class StyleHelper
    {
        public static Color PrimaryColor => Color.White;
        public static Color SecondaryColor => Color.FromArgb(224, 255, 255); // #E0FFFF
        public static Color AccentColor => Color.FromArgb(0, 206, 209); // #00CED1
        public static Color SuccessColor => Color.FromArgb(76, 175, 80);
        public static Color WarningColor => Color.FromArgb(255, 193, 7);
        public static Color ErrorColor => Color.FromArgb(244, 67, 54);

        public static Font DefaultFont => new Font("Franklin Gothic Medium", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
        public static Font TitleFont => new Font("Franklin Gothic Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
        public static Font HeaderFont => new Font("Franklin Gothic Medium", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);

        public static void ApplyFormStyle(Form form)
        {
            form.Font = DefaultFont;
            form.BackColor = PrimaryColor;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void ApplyButtonStyle(Button button, bool isPrimary = true)
        {
            button.BackColor = isPrimary ? AccentColor : SecondaryColor;
            button.ForeColor = isPrimary ? Color.White : Color.Black;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = DefaultFont;
            button.Cursor = Cursors.Hand;
        }

        public static void ApplyDataGridViewStyle(DataGridView dgv)
        {
            dgv.BackgroundColor = SecondaryColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 255);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
        }

        public static void ApplyTextBoxStyle(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = PrimaryColor;
        }

        public static void ApplyLabelStyle(Label label, bool isTitle = false)
        {
            label.Font = isTitle ? TitleFont : DefaultFont;
            label.ForeColor = Color.Black;
        }

        public static void ApplyComboBoxStyle(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public static void ApplyLoginFormStyle(Control control)
        {
            if (control is Form form)
            {
                form.BackColor = Color.White;
                form.Font = new Font("Arial", 9);
            }

            foreach (Control child in control.Controls)
            {
                ApplyLoginFormStyle(child);
            }
        }
    }
}
