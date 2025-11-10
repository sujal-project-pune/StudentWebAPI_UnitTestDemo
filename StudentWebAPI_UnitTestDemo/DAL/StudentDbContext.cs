using Microsoft.EntityFrameworkCore;
using StudentWebAPI_UnitTestDemo.Models;


namespace StudentWebAPI_UnitTestDemo.DAL
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Sujal Koli", Age = 22, Department = "Entc" },
                new Student { Id = 2, Name = "Rohit Patil", Age = 21, Department = "CS" }
            );
        }
    }
}
