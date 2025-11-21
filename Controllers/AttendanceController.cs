using Microsoft.AspNetCore.Mvc;
using WebAttendanceAPI.DTOs;
using WebAttendanceAPI.Services;

namespace WebAttendanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;
        private readonly ILogger<AttendanceController> _logger;

        public AttendanceController(IAttendanceService attendanceService, ILogger<AttendanceController> logger)
        {
            _attendanceService = attendanceService;
            _logger = logger;
        }

        /// <summary>
        /// Record check-in for a student
        /// </summary>
        [HttpPost("checkin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttendanceResponse>> CheckIn(CheckInRequest request)
        {
            try
            {
                if (request.StudentId <= 0)
                    return BadRequest("Valid StudentId is required.");

                var attendance = await _attendanceService.CheckInAsync(request);
                return Ok(attendance);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Student not found for check-in");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during check-in");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred during check-in.");
            }
        }

        /// <summary>
        /// Record check-out for a student
        /// </summary>
        [HttpPost("checkout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttendanceResponse>> CheckOut(CheckOutRequest request)
        {
            try
            {
                if (request.StudentId <= 0)
                    return BadRequest("Valid StudentId is required.");

                var attendance = await _attendanceService.CheckOutAsync(request);
                return Ok(attendance);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Student not found for check-out");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during check-out");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred during check-out.");
            }
        }

        /// <summary>
        /// Get attendance history for a student
        /// </summary>
        [HttpGet("student/{studentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<AttendanceHistoryResponse>>> GetStudentAttendanceHistory(int studentId)
        {
            try
            {
                if (studentId <= 0)
                    return BadRequest("Valid StudentId is required.");

                var history = await _attendanceService.GetStudentAttendanceHistoryAsync(studentId);
                return Ok(history);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Student not found: {StudentId}", studentId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving attendance history for student {StudentId}", studentId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving attendance history.");
            }
        }
    }
}
