using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChistayaPlaneta.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChistayaPlaneta.Tests
{
    [TestClass]
    public class ModelCreationTests
    {
        [TestMethod]
        public void BusinessPartner_Creation_Success()
        {
            // Arrange & Act
            var partner = new BusinessPartner
            {
                КодПартнера = 1,
                ТипПартнера = "ООО",
                ЮридическоеНаименование = "Тестовая компания"
            };

            // Assert
            Assert.IsNotNull(partner);
            Assert.AreEqual(1, partner.КодПартнера);
            Assert.AreEqual("ООО", partner.ТипПартнера);
        }

        [TestMethod]
        public void ServiceHistory_Creation_Success()
        {
            // Arrange & Act
            var history = new ServiceHistory
            {
                КодИстории = 1,
                НаименованиеУслуги = "Стирка",
                Количество = 5,
                Стоимость = 1000.50m
            };

            // Assert
            Assert.IsNotNull(history);
            Assert.AreEqual("Стирка", history.НаименованиеУслуги);
            Assert.AreEqual(5, history.Количество);
        }

        [TestMethod]
        public void BusinessPartner_DefaultValues_AreCorrect()
        {
            // Arrange & Act
            var partner = new BusinessPartner();

            // Assert
            Assert.AreEqual(0, partner.КодПартнера);
            Assert.IsNull(partner.ТипПартнера);
            Assert.AreEqual(0, partner.ТекущийРейтинг);
        }
    }
}
