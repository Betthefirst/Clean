using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    internal class ServiceHistory
    {
        public int КодИстории { get; set; }
        public int КодПартнера { get; set; }
        public int КодУслуги { get; set; }
        public string НаименованиеУслуги { get; set; }
        public int Количество { get; set; }
        public DateTime ДатаВыполнения { get; set; }
        public decimal Стоимость { get; set; }
        public string Статус { get; set; }
    }
}
