using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    public class Material
    {
        public int КодМатериала { get; set; }
        public string ТипМатериала { get; set; }
        public string НаименованиеМатериала { get; set; }
        public int КодПоставщика { get; set; }
        public decimal КоличествоВУпаковке { get; set; }
        public string ЕдиницаИзмерения { get; set; }
        public string Описание { get; set; }
        public string ПутьКИзображению { get; set; }
        public decimal Себестоимость { get; set; }
        public decimal ТекущийОстаток { get; set; }
        public decimal МинимальныйЗапас { get; set; }
        public string НаименованиеПоставщика { get; set; }
    }
}
