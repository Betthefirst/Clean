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
    public class RepositoryDataTests
    {
        private Repository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new Repository();
        }

        [TestMethod]
        public void GetAllPartners_ReturnsList_Success()
        {
            // Arrange & Act
            var result = _repository.GetAllPartners();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(List<BusinessPartner>));
        }

        [TestMethod]
        public void GetAllOrders_ReturnsList_Success()
        {
            // Arrange & Act
            var result = _repository.GetAllOrders();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(List<ProductionOrder>));
        }

        [TestMethod]
        public void GetServiceHistory_ValidId_ReturnsList_Success()
        {
            // Arrange
            int partnerId = 1;

            // Act
            var result = _repository.GetServiceHistoryByPartner(partnerId);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result, typeof(List<ServiceHistory>));
        }
    }
}
