using StudentWebAPI_UnitTestDemo.DAL;
using StudentWebAPI_UnitTestDemo.DAL.Repository;
using StudentWebAPI_UnitTestDemo.Models;

namespace StudentWebAPI_UnitTestDemo
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
            => await _studentRepository.GetAllAsync();

        public async Task<Student> GetStudentByIdAsync(int id)
            => await _studentRepository.GetByIdAsync(id);

        public async Task<Student> AddStudentAsync(Student student)
            => await _studentRepository.AddAsync(student);

        public async Task<Student> UpdateStudentAsync(int id, Student student)
            => await _studentRepository.UpdateAsync(id, student);

        public async Task<bool> DeleteStudentAsync(int id)
            => await _studentRepository.DeleteAsync(id);
    }
}
