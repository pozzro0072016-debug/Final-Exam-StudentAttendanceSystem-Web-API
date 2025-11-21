using WebAttendanceAPI.Models;

namespace WebAttendanceAPI.DTOs
{
    // Request DTOs
    public class CheckInRequest
    {
        public int StudentId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }

    public class CheckOutRequest
    {
        public int StudentId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }

    // Response DTO
    public class AttendanceResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; }
    }

    // Attendance history response
    public class AttendanceHistoryResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; }
    }
}
