namespace WebAttendanceAPI.DTOs
{
    // Request DTOs
    public class CreateStudentRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int ClassId { get; set; }
    }

    public class UpdateStudentRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int ClassId { get; set; }
    }

    // Response DTO
    public class StudentResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int ClassId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
