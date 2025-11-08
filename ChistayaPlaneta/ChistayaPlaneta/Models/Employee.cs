using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    public class Employee
    {
        public int КодСотрудника { get; set; }
        public string ФИО { get; set; }
        public DateTime ДатаРождения { get; set; }
        public string ПаспортныеДанные { get; set; }
        public string БанковскиеРеквизиты { get; set; }
        public int КодДолжности { get; set; }
        public string СостояниеЗдоровья { get; set; }
        public string НазваниеДолжности { get; set; }
        public string Телефон { get; set; }
        public string ЭлектроннаяПочта { get; set; }
    }
}
