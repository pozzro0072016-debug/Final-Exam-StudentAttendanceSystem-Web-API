namespace WebAttendanceAPI.Models
{
    public class Class
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string TeacherName { get; set; }

        // Navigation properties
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
