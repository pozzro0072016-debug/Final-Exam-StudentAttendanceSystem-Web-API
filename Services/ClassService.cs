using WebAttendanceAPI.DTOs;
using WebAttendanceAPI.Models;
using WebAttendanceAPI.Repositories;

namespace WebAttendanceAPI.Services
{
    public class ClassService : IClassService
    {
        private readonly IRepository<Class> _classRepository;

        public ClassService(IRepository<Class> classRepository)
        {
            _classRepository = classRepository;
        }

        public async Task<ClassResponse> GetClassByIdAsync(int id)
        {
            var classEntity = await _classRepository.GetByIdAsync(id);
            if (classEntity == null)
                throw new KeyNotFoundException($"Class with ID {id} not found.");

            return MapToResponse(classEntity);
        }

        public async Task<IEnumerable<ClassResponse>> GetAllClassesAsync()
        {
            var classes = await _classRepository.GetAllAsync();
            return classes.Select(MapToResponse).ToList();
        }

        public async Task<ClassResponse> CreateClassAsync(CreateClassRequest request)
        {
            var classEntity = new Class
            {
                Name = request.Name,
                TeacherName = request.TeacherName
            };

            await _classRepository.AddAsync(classEntity);
            await _classRepository.SaveChangesAsync();

            return MapToResponse(classEntity);
        }

        public async Task<ClassResponse> UpdateClassAsync(int id, UpdateClassRequest request)
        {
            var classEntity = await _classRepository.GetByIdAsync(id);
            if (classEntity == null)
                throw new KeyNotFoundException($"Class with ID {id} not found.");

            classEntity.Name = request.Name;
            classEntity.TeacherName = request.TeacherName;

            _classRepository.Update(classEntity);
            await _classRepository.SaveChangesAsync();

            return MapToResponse(classEntity);
        }

        public async Task DeleteClassAsync(int id)
        {
            var classEntity = await _classRepository.GetByIdAsync(id);
            if (classEntity == null)
                throw new KeyNotFoundException($"Class with ID {id} not found.");

            _classRepository.Delete(classEntity);
            await _classRepository.SaveChangesAsync();
        }

        private ClassResponse MapToResponse(Class classEntity)
        {
            return new ClassResponse
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                TeacherName = classEntity.TeacherName
            };
        }
    }
}
