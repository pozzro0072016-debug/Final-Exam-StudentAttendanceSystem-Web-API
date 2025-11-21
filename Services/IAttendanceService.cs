using WebAttendanceAPI.DTOs;

namespace WebAttendanceAPI.Services
{
    public interface IAttendanceService
    {
        Task<AttendanceResponse> CheckInAsync(CheckInRequest request);
        Task<AttendanceResponse> CheckOutAsync(CheckOutRequest request);
        Task<IEnumerable<AttendanceHistoryResponse>> GetStudentAttendanceHistoryAsync(int studentId);
    }
}
