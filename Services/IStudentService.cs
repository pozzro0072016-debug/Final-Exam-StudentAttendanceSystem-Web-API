using WebAttendanceAPI.DTOs;

namespace WebAttendanceAPI.Services
{
    public interface IStudentService
    {
        Task<StudentResponse> GetStudentByIdAsync(int id);
        Task<IEnumerable<StudentResponse>> GetAllStudentsAsync();
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request);
        Task<StudentResponse> UpdateStudentAsync(int id, UpdateStudentRequest request);
        Task DeleteStudentAsync(int id);
    }
}
