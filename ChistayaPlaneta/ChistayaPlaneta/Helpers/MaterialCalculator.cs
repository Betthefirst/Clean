using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChistayaPlaneta.Data;

namespace ChistayaPlaneta.Helpers
{
    internal class MaterialCalculator
    {
        /// <summary>
        /// Расчет количества материала для оказания услуг
        /// </summary>
        /// <param name="serviceTypeId">Идентификатор типа услуги</param>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <param name="serviceCount">Количество выполняемых услуг</param>
        /// <param name="serviceParameters">Параметры услуги (вес, площадь и т.д.)</param>
        /// <returns>Количество необходимого материала или -1 при ошибке</returns>
        public static int CalculateMaterialRequired(
            int serviceTypeId,
            int materialTypeId,
            int serviceCount,
            params double[] serviceParameters)
        {
            try
            {
                // Проверка входных параметров
                if (serviceTypeId <= 0 || materialTypeId <= 0 || serviceCount <= 0)
                    return -1;

                foreach (var parameter in serviceParameters)
                {
                    if (parameter <= 0)
                        return -1;
                }

                // Получаем данные из базы
                var repository = new Repository();
                var serviceType = repository.GetServiceTypeById(serviceTypeId);
                var materialType = repository.GetMaterialTypeById(materialTypeId);

                // Проверка существования типов
                if (serviceType == null || materialType == null)
                    return -1;

                // Расчет количества материала на одну услугу
                double materialPerService = 1.0;
                foreach (var parameter in serviceParameters)
                {
                    materialPerService *= parameter;
                }
                materialPerService *= (double)serviceType.КоэффициентТипа;

                // Учет перерасхода
                double totalMaterial = materialPerService * serviceCount;
                double wasteFactor = 1.0 + (double)materialType.ПроцентПерерасхода / 100.0;
                totalMaterial *= wasteFactor;

                // Округление вверх до целого числа
                return (int)Math.Ceiling(totalMaterial);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        /// <summary>
        /// Тестовый метод для демонстрации работы калькулятора
        /// </summary>
        public static void TestCalculation()
        {
            // Пример расчета для химчистки
            int serviceTypeId = 1; // Химчистка
            int materialTypeId = 2; // Моющее средство
            int serviceCount = 5;   // 5 услуг
            double weight = 2.5;    // Вес изделия 2.5 кг
            double area = 0.8;      // Площадь загрязнения 0.8 м²

            int materialRequired = CalculateMaterialRequired(
                serviceTypeId, materialTypeId, serviceCount, weight, area);

            if (materialRequired == -1)
            {
                MessageBox.Show("Ошибка в расчете материалов", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show($"Требуется материала: {materialRequired} единиц",
                              "Результат расчета", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
