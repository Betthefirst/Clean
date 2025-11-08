using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using ChistayaPlaneta.Models;
using System.Windows.Forms;

namespace ChistayaPlaneta.Data
{
    internal class Repository
    {
        private DatabaseHelper _dbHelper;

        private string _connectionString = "Data Source=DESKTOP-A99OV28;Initial Catalog=chistaya_planeta;Integrated Security=True;";

        public Repository()
        {
            _dbHelper = new DatabaseHelper();
        }

        public Employee AuthenticateEmployee(string login, string password)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // ИСПРАВЛЕННЫЙ ЗАПРОС - убраны пробелы в именах столбцов
                    var query = @"
                        SELECT КодСотрудника, ФИО, КодДолжности, Телефон, ЭлектроннаяПочта, Роль
                        FROM ШтатСотрудников 
                        WHERE (ЭлектроннаяПочта = @Login OR Телефон = @Login) 
                        AND КодСотрудника = @Password";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", Convert.ToInt32(password));

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Employee
                                {
                                    КодСотрудника = Convert.ToInt32(reader["КодСотрудника"]),
                                    ФИО = reader["ФИО"]?.ToString() ?? string.Empty,
                                    КодДолжности = Convert.ToInt32(reader["КодДолжности"]),
                                    Телефон = reader["Телефон"]?.ToString() ?? string.Empty,
                                    ЭлектроннаяПочта = reader["ЭлектроннаяПочта"]?.ToString() ?? string.Empty,
                                    НазваниеДолжности = reader["Роль"]?.ToString() ?? "Сотрудник"
                                };
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Ошибка базы данных: {sqlEx.Message}",
                              "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return null;
        }

        // Методы для работы с партнерами
        public List<BusinessPartner> GetAllPartners() => _dbHelper.GetBusinessPartners();
        public bool AddPartner(BusinessPartner partner) => _dbHelper.AddBusinessPartner(partner);
        public bool UpdatePartner(BusinessPartner partner) => _dbHelper.UpdateBusinessPartner(partner);
        public bool DeletePartner(int partnerId) => _dbHelper.DeleteBusinessPartner(partnerId);

        // Методы для работы с заказами
        public List<ProductionOrder> GetAllOrders() => _dbHelper.GetProductionOrders();

        // Дополнительные методы можно добавить по мере необходимости
        public List<Service> GetServices()
        {
            // Реализация получения услуг
            return new List<Service>();
        }

        public List<Employee> GetEmployees()
        {
            // Реализация получения сотрудников
            return new List<Employee>();
        }

        public List<Material> GetMaterials()
        {
            // Реализация получения материалов
            return new List<Material>();
        }

        public List<ServiceHistory> GetServiceHistoryByPartner(int partnerId)
        {
            var history = new List<ServiceHistory>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = @"
                SELECT 
                    sh.КодИстории,
                    sh.КодПартнера,
                    sh.КодУслуги,
                    s.НаименованиеУслуги,
                    sh.Количество,
                    sh.ДатаВыполнения,
                    sh.Стоимость,
                    sh.Статус
                FROM ИсторияУслуг sh
                INNER JOIN Услуги s ON sh.КодУслуги = s.КодУслуги
                WHERE sh.КодПартнера = @PartnerId
                ORDER BY sh.ДатаВыполнения DESC";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PartnerId", partnerId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                history.Add(new ServiceHistory
                                {
                                    КодИстории = Convert.ToInt32(reader["КодИстории"]),
                                    КодПартнера = Convert.ToInt32(reader["КодПартнера"]),
                                    КодУслуги = Convert.ToInt32(reader["КодУслуги"]),
                                    НаименованиеУслуги = reader["НаименованиеУслуги"]?.ToString() ?? string.Empty,
                                    Количество = Convert.ToInt32(reader["Количество"]),
                                    ДатаВыполнения = Convert.ToDateTime(reader["ДатаВыполнения"]),
                                    Стоимость = Convert.ToDecimal(reader["Стоимость"]),
                                    Статус = reader["Статус"]?.ToString() ?? "Выполнено"
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке истории услуг: {ex.Message}");
            }

            return history;
        }

        public ServiceType GetServiceTypeById(int serviceTypeId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "SELECT КодТипаУслуги, НазваниеТипа, КоэффициентТипа FROM ТипыУслуг WHERE КодТипаУслуги = @ServiceTypeId";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceTypeId", serviceTypeId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new ServiceType
                                {
                                    КодТипаУслуги = Convert.ToInt32(reader["КодТипаУслуги"]),
                                    НазваниеТипа = reader["НазваниеТипа"]?.ToString() ?? string.Empty,
                                    КоэффициентТипа = Convert.ToDecimal(reader["КоэффициентТипа"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке типа услуги: {ex.Message}");
            }

            return null;
        }

        public MaterialType GetMaterialTypeById(int materialTypeId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "SELECT КодТипаМатериала, НазваниеТипа, ПроцентПерерасхода FROM ТипыМатериалов WHERE КодТипаМатериала = @MaterialTypeId";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MaterialTypeId", materialTypeId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new MaterialType
                                {
                                    КодТипаМатериала = Convert.ToInt32(reader["КодТипаМатериала"]),
                                    НазваниеТипа = reader["НазваниеТипа"]?.ToString() ?? string.Empty,
                                    ПроцентПерерасхода = Convert.ToDecimal(reader["ПроцентПерерасхода"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке типа материала: {ex.Message}");
            }

            return null;
        }

        // Метод для получения тестовых данных (если БД еще не настроена)
        public List<ServiceHistory> GetTestServiceHistory(int partnerId)
        {
            return new List<ServiceHistory>
    {
        new ServiceHistory
        {
            КодИстории = 1,
            КодПартнера = partnerId,
            КодУслуги = 1,
            НаименованиеУслуги = "Химчистка пальто",
            Количество = 2,
            ДатаВыполнения = DateTime.Now.AddDays(-10),
            Стоимость = 2400,
            Статус = "Выполнено"
        },
        new ServiceHistory
        {
            КодИстории = 2,
            КодПартнера = partnerId,
            КодУслуги = 2,
            НаименованиеУслуги = "Стирка белья",
            Количество = 5,
            ДатаВыполнения = DateTime.Now.AddDays(-5),
            Стоимость = 1500,
            Статус = "Выполнено"
        },
        new ServiceHistory
        {
            КодИстории = 3,
            КодПартнера = partnerId,
            КодУслуги = 3,
            НаименованиеУслуги = "Ремонт одежды",
            Количество = 3,
            ДатаВыполнения = DateTime.Now.AddDays(-2),
            Стоимость = 900,
            Статус = "В работе"
        }
    };
        }
    }
}
