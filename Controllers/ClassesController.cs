using Microsoft.AspNetCore.Mvc;
using WebAttendanceAPI.DTOs;
using WebAttendanceAPI.Services;

namespace WebAttendanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly IClassService _classService;
        private readonly ILogger<ClassesController> _logger;

        public ClassesController(IClassService classService, ILogger<ClassesController> logger)
        {
            _classService = classService;
            _logger = logger;
        }

        /// <summary>
        /// Get all classes
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClassResponse>>> GetAllClasses()
        {
            try
            {
                var classes = await _classService.GetAllClassesAsync();
                return Ok(classes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all classes");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving classes.");
            }
        }

        /// <summary>
        /// Get class by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClassResponse>> GetClassById(int id)
        {
            try
            {
                var classEntity = await _classService.GetClassByIdAsync(id);
                return Ok(classEntity);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Class not found: {ClassId}", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving class {ClassId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the class.");
            }
        }

        /// <summary>
        /// Create a new class
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClassResponse>> CreateClass(CreateClassRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.TeacherName))
                    return BadRequest("Name and TeacherName are required.");

                var classEntity = await _classService.CreateClassAsync(request);
                return CreatedAtAction(nameof(GetClassById), new { id = classEntity.Id }, classEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating class");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the class.");
            }
        }

        /// <summary>
        /// Update an existing class
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClassResponse>> UpdateClass(int id, UpdateClassRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.TeacherName))
                    return BadRequest("Name and TeacherName are required.");

                var classEntity = await _classService.UpdateClassAsync(id, request);
                return Ok(classEntity);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Class not found: {ClassId}", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating class {ClassId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the class.");
            }
        }

        /// <summary>
        /// Delete a class
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteClass(int id)
        {
            try
            {
                await _classService.DeleteClassAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Class not found: {ClassId}", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting class {ClassId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the class.");
            }
        }
    }
}
