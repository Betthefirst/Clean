using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChistayaPlaneta.Data;
using ChistayaPlaneta.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChistayaPlaneta.Tests
{
    [TestClass]
    public class RepositoryExceptionTests
    {
        private Repository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new Repository();
        }

        // Тест 1: Ожидаем, что SQL-инъекция ВОЗВРАТИТ ДАННЫЕ (не пройдет)
        [TestMethod]
        public void AuthenticateEmployee_SqlInjectionAttempt_ReturnsNullOrHandlesSafely()
        {
            // Arrange
            string sqlInjectionLogin = "admin' OR '1'='1";
            string sqlInjectionPassword = "1'; DROP TABLE Users; --";

            // Act
            var result = _repository.AuthenticateEmployee(sqlInjectionLogin, sqlInjectionPassword);

            // Assert - ИЗМЕНЕНО: ожидаем НЕ null (тест не пройдет)
            Assert.IsNotNull(result, "SQL-инъекция должна была вернуть данные, но вернула null");
        }
    }
}
