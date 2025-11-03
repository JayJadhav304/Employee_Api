//using Employee_Api.Controllers;
//using Employee_Api.Models;
//using Employee_Api.Repositories;
//using Microsoft.AspNetCore.Mvc;
//using Moq;
//using NUnit.Framework;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Employee_Api.Tests
//{
//    [TestFixture]
//    public class EmployeesControllerTests
//    {
//        private Mock<IEmployeeRepository> _mockRepo;
//        private EmployeesController _controller;

//        [SetUp]
//        public void Setup()
//        {
//            _mockRepo = new Mock<IEmployeeRepository>();
//            _controller = new EmployeesController(_mockRepo.Object);
//        }

//        [Test]
//        public async Task GetEmployees_ReturnsAllEmployees()
//        {
//            // Arrange
//            var employees = new List<Employee>
//            {
//                new Employee { Id = 1, Name = "John" },
//                new Employee { Id = 2, Name = "Jane" }
//            };
//            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(employees);

//            // Act
//            var result = await _controller.GetEmployees();

//            // Assert
//            var okResult = result.Result as OkObjectResult;
//            Assert.IsNotNull(okResult);
//            var returnedEmployees = okResult.Value as IEnumerable<Employee>;
//            Assert.AreEqual(2, returnedEmployees.Count());
//        }

//        [Test]
//        public async Task GetEmployee_ExistingId_ReturnsEmployee()
//        {
//            // Arrange
//            var employee = new Employee { Id = 1, Name = "John" };
//            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(employee);

//            // Act
//            var result = await _controller.GetEmployee(1);

//            // Assert
//            var okResult = result.Result as OkObjectResult;
//            Assert.IsNotNull(okResult);
//            var returnedEmployee = okResult.Value as Employee;
//            Assert.AreEqual("John", returnedEmployee.Name);
//        }

//        [Test]
//        public async Task GetEmployee_NonExistingId_ReturnsNotFound()
//        {
//            // Arrange
//            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Employee)null);

//            // Act
//            var result = await _controller.GetEmployee(1);

//            // Assert
//            Assert.IsInstanceOf<NotFoundResult>(result.Result);
//        }

//        [Test]
//        public async Task CreateEmployee_ReturnsCreatedEmployee()
//        {
//            // Arrange
//            var employee = new Employee { Id = 1, Name = "John" };
//            _mockRepo.Setup(r => r.AddAsync(employee)).ReturnsAsync(employee);

//            // Act
//            var result = await _controller.CreateEmployee(employee);

//            // Assert
//            var createdResult = result.Result as CreatedAtActionResult;
//            Assert.IsNotNull(createdResult);
//            var returnedEmployee = createdResult.Value as Employee;
//            Assert.AreEqual(1, returnedEmployee.Id);
//        }

//        [Test]
//        public async Task UpdateEmployee_ValidId_ReturnsNoContent()
//        {
//            // Arrange
//            var employee = new Employee { Id = 1, Name = "John" };

//            // Act
//            var result = await _controller.UpdateEmployee(1, employee);

//            // Assert
//            Assert.IsInstanceOf<NoContentResult>(result);
//            _mockRepo.Verify(r => r.UpdateAsync(employee), Times.Once);
//        }

//        [Test]
//        public async Task UpdateEmployee_InvalidId_ReturnsBadRequest()
//        {
//            // Arrange
//            var employee = new Employee { Id = 1, Name = "John" };

//            // Act
//            var result = await _controller.UpdateEmployee(2, employee);

//            // Assert
//            Assert.IsInstanceOf<BadRequestResult>(result);
//        }

//        [Test]
//        public async Task DeleteEmployee_ReturnsNoContent()
//        {
//            // Arrange
//            _mockRepo.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

//            // Act
//            var result = await _controller.DeleteEmployee(1);

//            // Assert
//            Assert.IsInstanceOf<NoContentResult>(result);
//            _mockRepo.Verify(r => r.DeleteAsync(1), Times.Once);
//        }
//    }
//}
