using WebAttendanceAPI.DTOs;
using WebAttendanceAPI.Models;
using WebAttendanceAPI.Repositories;

namespace WebAttendanceAPI.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IRepository<Attendance> _attendanceRepository;
        private readonly IRepository<Student> _studentRepository;
        private const int LateThresholdMinutes = 30; // Students are marked late after 30 minutes

        public AttendanceService(IRepository<Attendance> attendanceRepository, IRepository<Student> studentRepository)
        {
            _attendanceRepository = attendanceRepository;
            _studentRepository = studentRepository;
        }

        public async Task<AttendanceResponse> CheckInAsync(CheckInRequest request)
        {
            // Validate student exists
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {request.StudentId} not found.");

            // Check if attendance record exists for this date
            var attendanceRecords = await _attendanceRepository.FindAsync(a =>
                a.StudentId == request.StudentId && a.Date.Date == request.Date.Date);

            var attendance = attendanceRecords.FirstOrDefault();

            if (attendance == null)
            {
                // Create new attendance record
                attendance = new Attendance
                {
                    StudentId = request.StudentId,
                    Date = request.Date,
                    CheckInTime = request.Date,
                    Status = AttendanceStatus.Present
                };
                await _attendanceRepository.AddAsync(attendance);
            }
            else
            {
                // Update existing record with check-in time
                attendance.CheckInTime = request.Date;
                attendance.Status = AttendanceStatus.Present;
                _attendanceRepository.Update(attendance);
            }

            await _attendanceRepository.SaveChangesAsync();
            return MapToResponse(attendance);
        }

        public async Task<AttendanceResponse> CheckOutAsync(CheckOutRequest request)
        {
            // Validate student exists
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {request.StudentId} not found.");

            // Find attendance record for this date
            var attendanceRecords = await _attendanceRepository.FindAsync(a =>
                a.StudentId == request.StudentId && a.Date.Date == request.Date.Date);

            var attendance = attendanceRecords.FirstOrDefault();

            if (attendance == null)
            {
                // Create new attendance record with checkout
                attendance = new Attendance
                {
                    StudentId = request.StudentId,
                    Date = request.Date,
                    CheckOutTime = request.Date,
                    Status = AttendanceStatus.Absent // Marked absent if only checkout, no check-in
                };
                await _attendanceRepository.AddAsync(attendance);
            }
            else
            {
                // Update checkout time
                attendance.CheckOutTime = request.Date;
                
                // Update status based on check-in time
                if (attendance.CheckInTime.HasValue)
                {
                    var timeDifference = attendance.CheckInTime.Value - attendance.Date;
                    attendance.Status = timeDifference.TotalMinutes > LateThresholdMinutes
                        ? AttendanceStatus.Late
                        : AttendanceStatus.Present;
                }
                
                _attendanceRepository.Update(attendance);
            }

            await _attendanceRepository.SaveChangesAsync();
            return MapToResponse(attendance);
        }

        public async Task<IEnumerable<AttendanceHistoryResponse>> GetStudentAttendanceHistoryAsync(int studentId)
        {
            // Validate student exists
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {studentId} not found.");

            var attendances = await _attendanceRepository.FindAsync(a => a.StudentId == studentId);
            
            return attendances
                .OrderByDescending(a => a.Date)
                .Select(a => MapToHistoryResponse(a, student.Name))
                .ToList();
        }

        private AttendanceResponse MapToResponse(Attendance attendance)
        {
            return new AttendanceResponse
            {
                Id = attendance.Id,
                StudentId = attendance.StudentId,
                Date = attendance.Date,
                CheckInTime = attendance.CheckInTime,
                CheckOutTime = attendance.CheckOutTime,
                Status = attendance.Status.ToString()
            };
        }

        private AttendanceHistoryResponse MapToHistoryResponse(Attendance attendance, string studentName)
        {
            return new AttendanceHistoryResponse
            {
                Id = attendance.Id,
                StudentId = attendance.StudentId,
                StudentName = studentName,
                Date = attendance.Date,
                CheckInTime = attendance.CheckInTime,
                CheckOutTime = attendance.CheckOutTime,
                Status = attendance.Status.ToString()
            };
        }
    }
}
