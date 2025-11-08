using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ChistayaPlaneta.Models;

namespace ChistayaPlaneta.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void BusinessPartner_ValidData_CreatesSuccessfully()
        {
            // Arrange & Act
            var partner = new BusinessPartner
            {
                КодПартнера = 1,
                ТипПартнера = "ООО",
                ЮридическоеНаименование = "Тестовая компания",
                ЮридическийАдрес = "г. Москва",
                ИНН = "1234567890",
                ФИОРуководителя = "Иванов И.И.",
                Телефон = "+79991234567",
                ЭлектроннаяПочта = "test@mail.ru",
                ТекущийРейтинг = 4.5m,
                ДатаРегистрации = DateTime.Now
            };

            // Assert
            Assert.IsNotNull(partner);
            Assert.AreEqual("Тестовая компания", partner.ЮридическоеНаименование);
            Assert.AreEqual(4.5m, partner.ТекущийРейтинг);
        }

        [TestMethod]
        public void BusinessPartner_DefaultValues_AreSetCorrectly()
        {
            // Arrange & Act
            var partner = new BusinessPartner();

            // Assert
            Assert.AreEqual(0, partner.КодПартнера);
            Assert.IsNull(partner.ТипПартнера);
            Assert.IsNull(partner.ЮридическоеНаименование);
            Assert.AreEqual(0, partner.ТекущийРейтинг);
            Assert.AreEqual(DateTime.MinValue, partner.ДатаРегистрации);
        }
    }
}
