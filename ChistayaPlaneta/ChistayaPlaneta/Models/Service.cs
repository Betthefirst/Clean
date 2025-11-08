using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    public class Service
    {
        public int КодУслуги { get; set; }
        public string КодУслугиВСистеме { get; set; }
        public string ТипУслуги { get; set; }
        public string НаименованиеУслуги { get; set; }
        public string Описание { get; set; }
        public string ПутьКИзображению { get; set; }
        public decimal МинСтоимостьДляПартнера { get; set; }
        public int НормаВремениМинуты { get; set; }
        public decimal? Себестоимость { get; set; }
        public int НомерЦеха { get; set; }
        public int ТребуетсяСотрудников { get; set; }
    }
}
