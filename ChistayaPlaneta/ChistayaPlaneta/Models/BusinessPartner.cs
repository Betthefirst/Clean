using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChistayaPlaneta.Models
{
    public class BusinessPartner
    {
        public int КодПартнера { get; set; }
        public string ТипПартнера { get; set; }
        public string ЮридическоеНаименование { get; set; }
        public string ЮридическийАдрес { get; set; }
        public string ИНН { get; set; }
        public string ФИОРуководителя { get; set; }
        public string Телефон { get; set; }
        public string ЭлектроннаяПочта { get; set; }
        public string ПутьКЛоготипу { get; set; }
        public decimal ТекущийРейтинг { get; set; }
        public DateTime ДатаРегистрации { get; set; }
    }
}
