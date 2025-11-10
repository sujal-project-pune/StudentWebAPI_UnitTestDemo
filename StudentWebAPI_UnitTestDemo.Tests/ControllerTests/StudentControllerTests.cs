using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentWebAPI_UnitTestDemo.Controllers;
using StudentWebAPI_UnitTestDemo.DAL;
using StudentWebAPI_UnitTestDemo.Models;
using Xunit;

namespace StudentWebAPI_UnitTestDemo.Tests.ControllerTests
{
    public class StudentControllerTests
    {
        private readonly Mock<IStudentService> _mockService;
        private readonly StudentController _controller;

        public StudentControllerTests()
        {
            _mockService = new Mock<IStudentService>();
            _controller = new StudentController(_mockService.Object);
        }

        [Fact]
        public async Task GetAllStudents_ShouldReturnOkResult_WithListOfStudents()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Sujal", Age = 22, Department = "ENTC" },
                new Student { Id = 2, Name = "Neha", Age = 21, Department = "CSE" }
            };

            _mockService.Setup(s => s.GetAllStudentsAsync()).ReturnsAsync(students);

            var result = await _controller.GetAllStudents();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnStudents = Assert.IsAssignableFrom<IEnumerable<Student>>(okResult.Value);
            Assert.Equal(2, returnStudents.Count());
        }

        [Fact]
        public async Task GetStudentById_ShouldReturnOk_WhenStudentExists()
        {
            var student = new Student { Id = 1, Name = "Sujal", Age = 22, Department = "ENTC" };
            _mockService.Setup(s => s.GetStudentByIdAsync(1)).ReturnsAsync(student);

            var result = await _controller.GetStudentById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnStudent = Assert.IsType<Student>(okResult.Value);
            Assert.Equal("Sujal", returnStudent.Name);
        }

        [Fact]
        public async Task GetStudentById_ShouldReturnNotFound_WhenStudentDoesNotExist()
        {
            _mockService.Setup(s => s.GetStudentByIdAsync(1)).ReturnsAsync((Student?)null);

            var result = await _controller.GetStudentById(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task AddStudent_ShouldReturnCreatedAtAction()
        {
            var student = new Student { Id = 3, Name = "Rohit", Age = 23, Department = "IT" };
            _mockService.Setup(s => s.AddStudentAsync(student)).ReturnsAsync(student);

            var result = await _controller.AddStudent(student);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnStudent = Assert.IsType<Student>(createdResult.Value);
            Assert.Equal("Rohit", returnStudent.Name);
        }

        [Fact]
        public async Task DeleteStudent_ShouldReturnNoContent_WhenSuccessful()
        {
            _mockService.Setup(s => s.DeleteStudentAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteStudent(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteStudent_ShouldReturnNotFound_WhenNotDeleted()
        {
            _mockService.Setup(s => s.DeleteStudentAsync(1)).ReturnsAsync(false);

            var result = await _controller.DeleteStudent(1);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
