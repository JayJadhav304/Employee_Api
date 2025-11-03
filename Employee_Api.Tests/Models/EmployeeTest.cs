using Employee_Api.Models;
using Assert = NUnit.Framework.Assert;

namespace Employee_Api.Tests.Models
{
    [TestFixture]
    public class EmployeeModelTests
    {
        [Test]
        public void Employee_DefaultConstructor_SetsDefaultValues()
        {
            var employee = new Employee();

            Assert.That(employee.Id, Is.EqualTo(0));
            Assert.That(employee.Name, Is.EqualTo(" "));
            Assert.That(employee.Department, Is.EqualTo(" "));
            Assert.That(employee.Salary, Is.EqualTo(0m));
        }

        [Test]
        public void Employee_SetAndGetProperties_WorkCorrectly()
        {
            var employee = new Employee
            {
                Id = 101,
                Name = "John Doe",
                Department = "Finance",
                Salary = 75000.50m
            };

            Assert.That(employee.Id, Is.EqualTo(101));
            Assert.That(employee.Name, Is.EqualTo("John Doe"));
            Assert.That(employee.Department, Is.EqualTo("Finance"));
            Assert.That(employee.Salary, Is.EqualTo(75000.50m));
        }

        [Test]
        public void Employee_Name_CanBeUpdated()
        {
            var employee = new Employee { Name = "Initial" };
            employee.Name = "Updated";

            Assert.That(employee.Name, Is.EqualTo("Updated"));
        }

        [Test]
        public void Employee_Department_CanBeUpdated()
        {
            var employee = new Employee { Department = "HR" };
            employee.Department = "IT";

            Assert.That(employee.Department, Is.EqualTo("IT"));
        }

        [Test]
        public void Employee_Salary_CanBeUpdated()
        {
            var employee = new Employee { Salary = 50000m };
            employee.Salary = 60000m;

            Assert.That(employee.Salary, Is.EqualTo(60000m));
        }

        [Test]
        public void Employee_Id_CanBeUpdated()
        {
            var employee = new Employee { Id = 1 };
            employee.Id = 2;

            Assert.That(employee.Id, Is.EqualTo(2));
        }
    }
}