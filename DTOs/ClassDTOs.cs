namespace WebAttendanceAPI.DTOs
{
    // Request DTOs
    public class CreateClassRequest
    {
        public string Name { get; set; }
        public string TeacherName { get; set; }
    }

    public class UpdateClassRequest
    {
        public string Name { get; set; }
        public string TeacherName { get; set; }
    }

    // Response DTO
    public class ClassResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string TeacherName { get; set; }
    }

    // Response with students
    public class ClassDetailResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string TeacherName { get; set; }
        public List<StudentResponse> Students { get; set; }
    }
}
