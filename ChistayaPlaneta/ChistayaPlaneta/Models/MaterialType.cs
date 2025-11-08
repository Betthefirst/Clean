using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    internal class MaterialType
    {
        public int КодТипаМатериала { get; set; }
        public string НазваниеТипа { get; set; }
        public decimal ПроцентПерерасхода { get; set; }
    }
}
