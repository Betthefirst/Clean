using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using ChistayaPlaneta.Models;

namespace ChistayaPlaneta.Data
{
    internal class DatabaseHelper
    {
        public List<BusinessPartner> GetBusinessPartners()
        {
            var partners = new List<BusinessPartner>();

            using (var connection = ConnectionManager.GetConnection())
            {
                var command = new SqlCommand(@"
                    SELECT * FROM БизнесПартнеры 
                    ORDER BY ЮридическоеНаименование", connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        partners.Add(new BusinessPartner
                        {
                            КодПартнера = (int)reader["КодПартнера"],
                            ТипПартнера = reader["ТипПартнера"].ToString(),
                            ЮридическоеНаименование = reader["ЮридическоеНаименование"].ToString(),
                            ЮридическийАдрес = reader["ЮридическийАдрес"].ToString(),
                            ИНН = reader["ИНН"].ToString(),
                            ФИОРуководителя = reader["ФИОРуководителя"].ToString(),
                            Телефон = reader["Телефон"]?.ToString() ?? "",
                            ЭлектроннаяПочта = reader["ЭлектроннаяПочта"]?.ToString() ?? "",
                            ПутьКЛоготипу = reader["ПутьКЛоготипу"]?.ToString() ?? "",
                            ТекущийРейтинг = (decimal)reader["ТекущийРейтинг"]
                        });
                    }
                }
            }

            return partners;
        }

        public List<ProductionOrder> GetProductionOrders()
        {
            var orders = new List<ProductionOrder>();

            using (var connection = ConnectionManager.GetConnection())
            {
                var command = new SqlCommand(@"
                    SELECT po.*, bp.ЮридическоеНаименование as НаименованиеПартнера,
                           s.ФИО as ФИОМенеджера
                    FROM ПроизводственныеЗаказы po
                    LEFT JOIN БизнесПартнеры bp ON po.КодПартнера = bp.КодПартнера
                    LEFT JOIN ШтатСотрудников s ON po.КодМенеджера = s.КодСотрудника
                    ORDER BY po.ДатаСоздания DESC", connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new ProductionOrder
                        {
                            КодЗаказа = (int)reader["КодЗаказа"],
                            КодПартнера = (int)reader["КодПартнера"],
                            КодМенеджера = reader["КодМенеджера"] as int?,
                            ДатаСоздания = (DateTime)reader["ДатаСоздания"],
                            СуммаПредоплаты = reader["СуммаПредоплаты"] as decimal?,
                            ДатаПредоплаты = reader["ДатаПредоплаты"] as DateTime?,
                            ОбщаяСумма = (decimal)reader["ОбщаяСумма"],
                            СтатусЗаказа = reader["СтатусЗаказа"].ToString(),
                            ДатаВыполнения = reader["ДатаВыполнения"] as DateTime?,
                            ДатаПолучения = reader["ДатаПолучения"] as DateTime?,
                            НаименованиеПартнера = reader["НаименованиеПартнера"].ToString(),
                            ФИОМенеджера = reader["ФИОМенеджера"]?.ToString() ?? "Не назначен"
                        });
                    }
                }
            }

            return orders;
        }

        public bool AddBusinessPartner(BusinessPartner partner)
        {
            try
            {
                using (var connection = ConnectionManager.GetConnection())
                {
                    var command = new SqlCommand(@"
                        INSERT INTO БизнесПартнеры 
                        (ТипПартнера, ЮридическоеНаименование, ЮридическийАдрес, ИНН, 
                         ФИОРуководителя, Телефон, ЭлектроннаяПочта, ПутьКЛоготипу, ТекущийРейтинг)
                        VALUES (@ТипПартнера, @ЮридическоеНаименование, @ЮридическийАдрес, @ИНН, 
                                @ФИОРуководителя, @Телефон, @ЭлектроннаяПочта, @ПутьКЛоготипу, 5.0)", connection);

                    command.Parameters.AddWithValue("@ТипПартнера", partner.ТипПартнера);
                    command.Parameters.AddWithValue("@ЮридическоеНаименование", partner.ЮридическоеНаименование);
                    command.Parameters.AddWithValue("@ЮридическийАдрес", partner.ЮридическийАдрес);
                    command.Parameters.AddWithValue("@ИНН", partner.ИНН);
                    command.Parameters.AddWithValue("@ФИОРуководителя", partner.ФИОРуководителя);
                    command.Parameters.AddWithValue("@Телефон", (object)partner.Телефон ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ЭлектроннаяПочта", (object)partner.ЭлектроннаяПочта ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ПутьКЛоготипу", (object)partner.ПутьКЛоготипу ?? DBNull.Value);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Ошибка уникальности
                {
                    throw new Exception("Партнер с таким ИНН уже существует");
                }
                throw new Exception($"Ошибка базы данных: {ex.Message}");
            }
        }

        public bool UpdateBusinessPartner(BusinessPartner partner)
        {
            using (var connection = ConnectionManager.GetConnection())
            {
                var command = new SqlCommand(@"
                    UPDATE БизнесПартнеры 
                    SET ТипПартнера = @ТипПартнера,
                        ЮридическоеНаименование = @ЮридическоеНаименование,
                        ЮридическийАдрес = @ЮридическийАдрес,
                        ИНН = @ИНН,
                        ФИОРуководителя = @ФИОРуководителя,
                        Телефон = @Телефон,
                        ЭлектроннаяПочта = @ЭлектроннаяПочта,
                        ПутьКЛоготипу = @ПутьКЛоготипу
                    WHERE КодПартнера = @КодПартнера", connection);

                command.Parameters.AddWithValue("@КодПартнера", partner.КодПартнера);
                command.Parameters.AddWithValue("@ТипПартнера", partner.ТипПартнера);
                command.Parameters.AddWithValue("@ЮридическоеНаименование", partner.ЮридическоеНаименование);
                command.Parameters.AddWithValue("@ЮридическийАдрес", partner.ЮридическийАдрес);
                command.Parameters.AddWithValue("@ИНН", partner.ИНН);
                command.Parameters.AddWithValue("@ФИОРуководителя", partner.ФИОРуководителя);
                command.Parameters.AddWithValue("@Телефон", (object)partner.Телефон ?? DBNull.Value);
                command.Parameters.AddWithValue("@ЭлектроннаяПочта", (object)partner.ЭлектроннаяПочта ?? DBNull.Value);
                command.Parameters.AddWithValue("@ПутьКЛоготипу", (object)partner.ПутьКЛоготипу ?? DBNull.Value);

                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteBusinessPartner(int partnerId)
        {
            using (var connection = ConnectionManager.GetConnection())
            {
                var command = new SqlCommand("DELETE FROM БизнесПартнеры WHERE КодПартнера = @КодПартнера", connection);
                command.Parameters.AddWithValue("@КодПартнера", partnerId);

                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}
