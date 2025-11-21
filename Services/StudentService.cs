using WebAttendanceAPI.DTOs;
using WebAttendanceAPI.Models;
using WebAttendanceAPI.Repositories;

namespace WebAttendanceAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<Class> _classRepository;

        public StudentService(IRepository<Student> studentRepository, IRepository<Class> classRepository)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
        }

        public async Task<StudentResponse> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {id} not found.");

            return MapToResponse(student);
        }

        public async Task<IEnumerable<StudentResponse>> GetAllStudentsAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            return students.Select(MapToResponse).ToList();
        }

        public async Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request)
        {
            // Validate that the class exists
            var classEntity = await _classRepository.GetByIdAsync(request.ClassId);
            if (classEntity == null)
                throw new KeyNotFoundException($"Class with ID {request.ClassId} not found.");

            var student = new Student
            {
                Name = request.Name,
                Email = request.Email,
                ClassId = request.ClassId,
                CreatedDate = DateTime.UtcNow
            };

            await _studentRepository.AddAsync(student);
            await _studentRepository.SaveChangesAsync();

            return MapToResponse(student);
        }

        public async Task<StudentResponse> UpdateStudentAsync(int id, UpdateStudentRequest request)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {id} not found.");

            // Validate that the new class exists if changing class
            if (student.ClassId != request.ClassId)
            {
                var classEntity = await _classRepository.GetByIdAsync(request.ClassId);
                if (classEntity == null)
                    throw new KeyNotFoundException($"Class with ID {request.ClassId} not found.");
            }

            student.Name = request.Name;
            student.Email = request.Email;
            student.ClassId = request.ClassId;

            _studentRepository.Update(student);
            await _studentRepository.SaveChangesAsync();

            return MapToResponse(student);
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {id} not found.");

            _studentRepository.Delete(student);
            await _studentRepository.SaveChangesAsync();
        }

        private StudentResponse MapToResponse(Student student)
        {
            return new StudentResponse
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                ClassId = student.ClassId,
                CreatedDate = student.CreatedDate
            };
        }
    }
}
