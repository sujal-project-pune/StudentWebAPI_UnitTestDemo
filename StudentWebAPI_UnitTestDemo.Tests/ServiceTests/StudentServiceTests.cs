using Moq;
using StudentWebAPI_UnitTestDemo.DAL;
using StudentWebAPI_UnitTestDemo.DAL.Repository;
using StudentWebAPI_UnitTestDemo.Models;
using StudentWebAPI_UnitTestDemo;
using Xunit;

namespace StudentWebAPI_UnitTestDemo.Tests.ServiceTests
{
    public class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> _mockRepo;
        private readonly StudentService _service;

       
        public StudentServiceTests()
        {
            _mockRepo = new Mock<IStudentRepository>();
            _service = new StudentService(_mockRepo.Object); 
        }

        [Fact]
        public async Task GetAllStudents_ShouldReturnAllStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Sujal", Age = 22, Department = "ENTC" },
                new Student { Id = 2, Name = "Yash", Age = 21, Department = "CSE" }
            };

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(students);

            // Act
            var result = await _service.GetAllStudentsAsync();

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetStudentById_ShouldReturnCorrectStudent()
        {
            var student = new Student { Id = 1, Name = "Sujal", Age = 22, Department = "ENTC" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);

            var result = await _service.GetStudentByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Sujal", result.Name);
        }

        [Fact]
        public async Task AddStudent_ShouldCallRepositoryAddAsync()
        {
            var student = new Student { Id = 3, Name = "Rohit", Age = 23, Department = "IT" };

            _mockRepo.Setup(r => r.AddAsync(student)).ReturnsAsync(student);

            var result = await _service.AddStudentAsync(student);

            _mockRepo.Verify(r => r.AddAsync(student), Times.Once);
            Assert.Equal("Rohit", result.Name);
        }

        [Fact]
        public async Task UpdateStudent_ShouldReturnUpdatedStudent()
        {
            var student = new Student { Id = 1, Name = "Sujal Updated", Age = 23, Department = "ENTC" };
            _mockRepo.Setup(r => r.UpdateAsync(1, student)).ReturnsAsync(student);

            var result = await _service.UpdateStudentAsync(1, student);

            Assert.Equal("Sujal Updated", result.Name);
        }

        [Fact]
        public async Task DeleteStudent_ShouldReturnTrueWhenDeleted()
        {
            _mockRepo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _service.DeleteStudentAsync(1);

            Assert.True(result);
        }
    }
}
