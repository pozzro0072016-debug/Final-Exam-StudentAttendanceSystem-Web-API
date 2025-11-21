using WebAttendanceAPI.DTOs;

namespace WebAttendanceAPI.Services
{
    public interface IClassService
    {
        Task<ClassResponse> GetClassByIdAsync(int id);
        Task<IEnumerable<ClassResponse>> GetAllClassesAsync();
        Task<ClassResponse> CreateClassAsync(CreateClassRequest request);
        Task<ClassResponse> UpdateClassAsync(int id, UpdateClassRequest request);
        Task DeleteClassAsync(int id);
    }
}
