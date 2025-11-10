using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentWebAPI_UnitTestDemo.Models;

namespace StudentWebAPI_UnitTestDemo.DAL
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task<Student> AddAsync(Student student);
        Task<Student?> UpdateAsync(int id, Student student);
        Task<bool> DeleteAsync(int id);
    }
}
