using Microsoft.EntityFrameworkCore;
using StudentWebAPI_UnitTestDemo.DAL;
using StudentWebAPI_UnitTestDemo.DAL.Repository;
using StudentWebAPI_UnitTestDemo.Models;
using Xunit;
using Microsoft.EntityFrameworkCore.InMemory;

namespace StudentWebAPI_UnitTestDemo.Tests.RepositoryTests
{
    public class StudentRepositoryTests
    {
        private StudentRepository GetRepositoryWithData(out StudentDbContext context)
        {
            var options = new DbContextOptionsBuilder<StudentDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // fresh DB
                .Options;

            context = new StudentDbContext(options);
            context.Students.AddRange(
                new Student { Id = 1, Name = "Sujal", Age = 22, Department = "ENTC" },
                new Student { Id = 2, Name = "Neha", Age = 21, Department = "CSE" }
            );
            context.SaveChanges();

            return new StudentRepository(context);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllStudents()
        {
            var repo = GetRepositoryWithData(out _);
            var result = await repo.GetAllAsync();
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectStudent()
        {
            var repo = GetRepositoryWithData(out _);
            var student = await repo.GetByIdAsync(1);
            Assert.NotNull(student);
            Assert.Equal("Sujal", student.Name);
        }

        [Fact]
        public async Task AddAsync_ShouldAddNewStudent()
        {
            var repo = GetRepositoryWithData(out var context);
            var newStudent = new Student { Id = 3, Name = "Rohit", Age = 23, Department = "IT" };

            await repo.AddAsync(newStudent);
            Assert.Equal(3, context.Students.Count());
        }

        [Fact]
        public async Task UpdateAsync_ShouldModifyExistingStudent()
        {
            var repo = GetRepositoryWithData(out var context);
            var updated = new Student { Name = "Sujal Koli", Age = 23, Department = "ENTC" };

            var result = await repo.UpdateAsync(1, updated);

            Assert.NotNull(result);
            Assert.Equal("Sujal Koli", result.Name);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveStudent()
        {
            var repo = GetRepositoryWithData(out var context);
            var success = await repo.DeleteAsync(1);

            Assert.True(success);
            Assert.Single(context.Students); // one student left
        }
    }
}
