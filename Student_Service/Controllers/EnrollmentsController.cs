using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Student_Service.Models;
using Student_Service.Services;

namespace Student_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private static readonly List<Enrollment> _enrollments = new();
        private static int _nextId = 1;

        private readonly ICourseService _courseService;

        public EnrollmentsController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Enrollment>> GetEnrollments()
        {
            return Ok(_enrollments);
        }

        [HttpPost]
        public async Task<ActionResult<Enrollment>> EnrollStudent(EnrollmentRequest request)
        {
            // Validate course exists
            var course = await _courseService.GetCourseAsync(request.CourseId);
            if (course == null)
            {
                return BadRequest($"Course with ID {request.CourseId} not found");
            }

            var enrollment = new Enrollment
            {
                Id = _nextId++,
                StudentId = request.StudentId,
                StudentName = request.StudentName,
                CourseId = request.CourseId,
                CourseTitle = course.Title,
                EnrollmentDate = DateTime.UtcNow
            };

            _enrollments.Add(enrollment);

            return CreatedAtAction(nameof(GetEnrollments), enrollment);
        }
    }
}
