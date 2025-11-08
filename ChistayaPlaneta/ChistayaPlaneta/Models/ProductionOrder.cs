using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    public class ProductionOrder
    {
        public int КодЗаказа { get; set; }
        public int КодПартнера { get; set; }
        public int? КодМенеджера { get; set; }
        public DateTime ДатаСоздания { get; set; }
        public decimal? СуммаПредоплаты { get; set; }
        public DateTime? ДатаПредоплаты { get; set; }
        public decimal ОбщаяСумма { get; set; }
        public string СтатусЗаказа { get; set; }
        public DateTime? ДатаВыполнения { get; set; }
        public DateTime? ДатаПолучения { get; set; }
        public string НаименованиеПартнера { get; set; }
        public string ФИОМенеджера { get; set; }
    }
}
