namespace WebAttendanceAPI.Models
{
    public enum AttendanceStatus
    {
        Present,
        Late,
        Absent
    }

    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;

        // Navigation properties
        public virtual Student Student { get; set; }
    }
}
