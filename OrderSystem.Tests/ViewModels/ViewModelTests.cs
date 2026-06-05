using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using OrderSystem.Orders;
using OrderSystem.SharedKernel;
using OrderSystem.UI;

namespace OrderSystem.Tests.ViewModels
{
    public class ViewModelTests
    {
       /* [Fact]
        [Trait("Category", "Unit")]
        public void CreateOrder_ShouldRefreshOrders()
        {
            // Arrange
            var queryMock = new Mock<IOrderQueryService>();
            var commandMock = new Mock<IOrderCommandService>();

            queryMock
                .SetupSequence(x => x.GetAllOrders())
                .Returns(new List<Order>())
                .Returns(new List<Order>
                {
            new Order
            {
                Customer = "Ana",
                Total = 100
            }
                });

            var viewModel = new OrderViewModel(
                queryMock.Object,
                commandMock.Object);

            viewModel.AddItem("Tastatura", "50", "2");

            // Act
            viewModel.CreateOrder("Ana");

            // Assert
            Assert.Single(viewModel.Orders);
            Assert.Equal("Ana", viewModel.Orders[0].Customer);
            Assert.Equal(100, viewModel.Orders[0].Total);
        }*/
      


    }
}
