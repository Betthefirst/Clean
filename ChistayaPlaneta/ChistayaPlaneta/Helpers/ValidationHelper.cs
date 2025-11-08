using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ChistayaPlaneta.Helpers
{
    internal class ValidationHelper
    {
        public static bool ValidateRequiredField(Control control, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(control.Text))
            {
                MessageBox.Show($"Поле '{fieldName}' обязательно для заполнения", "Ошибка валидации",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return false;
            }
            return true;
        }

        public static bool ValidateINN(string inn)
        {
            if (string.IsNullOrWhiteSpace(inn))
                return false;

            // Проверка ИНН (10 или 12 цифр)
            var regex = new Regex(@"^\d{10}$|^\d{12}$");
            return regex.IsMatch(inn);
        }

        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // Email не обязателен

            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
        }

        public static bool ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true; // Телефон не обязателен

            // Российские номера телефонов
            var regex = new Regex(@"^(\+7|8)?[\s\-]?\(?[0-9]{3}\)?[\s\-]?[0-9]{3}[\s\-]?[0-9]{2}[\s\-]?[0-9]{2}$");
            return regex.IsMatch(phone);
        }

        public static bool ValidateDecimal(string value, out decimal result)
        {
            return decimal.TryParse(value, out result) && result >= 0;
        }

        public static bool ValidateInteger(string value, out int result)
        {
            return int.TryParse(value, out result) && result >= 0;
        }

        public static void SetError(Control control, ErrorProvider errorProvider, string message)
        {
            errorProvider.SetError(control, message);
        }

        public static void ClearError(Control control, ErrorProvider errorProvider)
        {
            errorProvider.SetError(control, string.Empty);
        }
    }
}
