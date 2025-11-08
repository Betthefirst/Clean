using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    public class Supplier
    {
        public int КодПоставщика { get; set; }
        public string ТипПоставщика { get; set; }
        public string Наименование { get; set; }
        public string ИНН { get; set; }
        public string КонтактноеЛицо { get; set; }
        public string Телефон { get; set; }
        public string ЭлектроннаяПочта { get; set; }
        public string Адрес { get; set; }
    }
}
