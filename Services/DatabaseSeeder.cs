using WebAttendanceAPI.Data;
using WebAttendanceAPI.Models;

namespace WebAttendanceAPI.Services
{
    /// <summary>
    /// Service for seeding sample data into the database
    /// </summary>
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(ApplicationDbContext context, ILogger<DatabaseSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Seeds the database with sample classes, students, and attendance records
        /// </summary>
        public async Task SeedAsync()
        {
            try
            {
                // Check if data already exists
                if (_context.Classes.Any())
                {
                    _logger.LogInformation("Database already contains data. Skipping seed.");
                    return;
                }

                _logger.LogInformation("Starting database seed...");

                // Seed Classes
                var classes = SeedClasses();
                await _context.Classes.AddRangeAsync(classes);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Seeded {classes.Count} classes");

                // Seed Students
                var students = SeedStudents(classes);
                await _context.Students.AddRangeAsync(students);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Seeded {students.Count} students");

                // Seed Attendance
                var attendances = SeedAttendances(students);
                await _context.Attendances.AddRangeAsync(attendances);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Seeded {attendances.Count} attendance records");

                _logger.LogInformation("Database seed completed successfully!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding the database");
                throw;
            }
        }

        /// <summary>
        /// Creates sample classes
        /// </summary>
        private List<Class> SeedClasses()
        {
            return new List<Class>
            {
                new Class
                {
                    Name = "Grade 10 - Section A",
                    TeacherName = "Mr. John Smith"
                },
                new Class
                {
                    Name = "Grade 10 - Section B",
                    TeacherName = "Ms. Sarah Johnson"
                },
                new Class
                {
                    Name = "Grade 11 - Section A",
                    TeacherName = "Mr. Robert Brown"
                },
                new Class
                {
                    Name = "Grade 11 - Section B",
                    TeacherName = "Ms. Emily Davis"
                },
                new Class
                {
                    Name = "Grade 12 - Section A",
                    TeacherName = "Mr. Michael Wilson"
                }
            };
        }

        /// <summary>
        /// Creates sample students
        /// </summary>
        private List<Student> SeedStudents(List<Class> classes)
        {
            var students = new List<Student>();

            // Students for Grade 10 - Section A (ClassId = 1)
            students.AddRange(new List<Student>
            {
                new Student
                {
                    Name = "Alice Anderson",
                    Email = "alice.anderson@school.edu",
                    ClassId = classes[0].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "Bob Baker",
                    Email = "bob.baker@school.edu",
                    ClassId = classes[0].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "Charlie Chen",
                    Email = "charlie.chen@school.edu",
                    ClassId = classes[0].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "Diana Davis",
                    Email = "diana.davis@school.edu",
                    ClassId = classes[0].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "Ethan Evans",
                    Email = "ethan.evans@school.edu",
                    ClassId = classes[0].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                }
            });

            // Students for Grade 10 - Section B (ClassId = 2)
            students.AddRange(new List<Student>
            {
                new Student
                {
                    Name = "Fiona Foster",
                    Email = "fiona.foster@school.edu",
                    ClassId = classes[1].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "George Garcia",
                    Email = "george.garcia@school.edu",
                    ClassId = classes[1].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "Hannah Harris",
                    Email = "hannah.harris@school.edu",
                    ClassId = classes[1].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "Isaac Ingram",
                    Email = "isaac.ingram@school.edu",
                    ClassId = classes[1].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                },
                new Student
                {
                    Name = "Julia Jackson",
                    Email = "julia.jackson@school.edu",
                    ClassId = classes[1].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-3)
                }
            });

            // Students for Grade 11 - Section A (ClassId = 3)
            students.AddRange(new List<Student>
            {
                new Student
                {
                    Name = "Kevin King",
                    Email = "kevin.king@school.edu",
                    ClassId = classes[2].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Liam Lewis",
                    Email = "liam.lewis@school.edu",
                    ClassId = classes[2].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Mia Miller",
                    Email = "mia.miller@school.edu",
                    ClassId = classes[2].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Noah Nelson",
                    Email = "noah.nelson@school.edu",
                    ClassId = classes[2].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Olivia Owen",
                    Email = "olivia.owen@school.edu",
                    ClassId = classes[2].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                }
            });

            // Students for Grade 11 - Section B (ClassId = 4)
            students.AddRange(new List<Student>
            {
                new Student
                {
                    Name = "Peter Parker",
                    Email = "peter.parker@school.edu",
                    ClassId = classes[3].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Quinn Quinn",
                    Email = "quinn.quinn@school.edu",
                    ClassId = classes[3].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Rachel Rodriguez",
                    Email = "rachel.rodriguez@school.edu",
                    ClassId = classes[3].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Samuel Scott",
                    Email = "samuel.scott@school.edu",
                    ClassId = classes[3].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                },
                new Student
                {
                    Name = "Tina Taylor",
                    Email = "tina.taylor@school.edu",
                    ClassId = classes[3].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-2)
                }
            });

            // Students for Grade 12 - Section A (ClassId = 5)
            students.AddRange(new List<Student>
            {
                new Student
                {
                    Name = "Uma Upadhyay",
                    Email = "uma.upadhyay@school.edu",
                    ClassId = classes[4].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-1)
                },
                new Student
                {
                    Name = "Victor Valencia",
                    Email = "victor.valencia@school.edu",
                    ClassId = classes[4].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-1)
                },
                new Student
                {
                    Name = "Wendy White",
                    Email = "wendy.white@school.edu",
                    ClassId = classes[4].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-1)
                },
                new Student
                {
                    Name = "Xavier Xavier",
                    Email = "xavier.xavier@school.edu",
                    ClassId = classes[4].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-1)
                },
                new Student
                {
                    Name = "Yasmin Young",
                    Email = "yasmin.young@school.edu",
                    ClassId = classes[4].Id,
                    CreatedDate = DateTime.UtcNow.AddMonths(-1)
                }
            });

            return students;
        }

        /// <summary>
        /// Creates sample attendance records for the last 20 days
        /// </summary>
        private List<Attendance> SeedAttendances(List<Student> students)
        {
            var attendances = new List<Attendance>();
            var random = new Random(42); // Use fixed seed for reproducibility

            // Generate attendance for the last 20 days
            for (int dayOffset = 20; dayOffset >= 0; dayOffset--)
            {
                var date = DateTime.UtcNow.AddDays(-dayOffset);

                // Skip weekends
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                foreach (var student in students)
                {
                    // 85% of students attend on any given day
                    if (random.Next(100) < 85)
                    {
                        var checkInTime = date.AddHours(9); // School starts at 9 AM

                        // 80% arrive on time, 20% arrive late (within 30 min to 1 hour)
                        if (random.Next(100) < 80)
                        {
                            // On time (0-30 minutes after 9 AM)
                            checkInTime = checkInTime.AddMinutes(random.Next(0, 31));
                        }
                        else
                        {
                            // Late (30-60 minutes after 9 AM)
                            checkInTime = checkInTime.AddMinutes(random.Next(31, 61));
                        }

                        // Check out time (4-8 hours after check in, typically at 5 PM)
                        var checkOutTime = checkInTime.AddHours(random.Next(4, 9));

                        // Determine status based on check-in time
                        var status = DetermineStatus(date, checkInTime);

                        attendances.Add(new Attendance
                        {
                            StudentId = student.Id,
                            Date = date,
                            CheckInTime = checkInTime,
                            CheckOutTime = checkOutTime,
                            Status = status
                        });
                    }
                    else
                    {
                        // Student absent (no check-in)
                        attendances.Add(new Attendance
                        {
                            StudentId = student.Id,
                            Date = date,
                            CheckInTime = null,
                            CheckOutTime = null,
                            Status = AttendanceStatus.Absent
                        });
                    }
                }
            }

            return attendances;
        }

        /// <summary>
        /// Determines attendance status based on check-in time
        /// </summary>
        private AttendanceStatus DetermineStatus(DateTime date, DateTime checkInTime)
        {
            var scheduledTime = date.AddHours(9); // School starts at 9 AM
            var timeDifference = checkInTime - scheduledTime;

            // 30 minute threshold for late
            if (timeDifference.TotalMinutes > 30)
                return AttendanceStatus.Late;

            return AttendanceStatus.Present;
        }
    }
}
