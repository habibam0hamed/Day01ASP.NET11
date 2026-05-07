using Microsoft.AspNetCore.Mvc;
using CourseAPI.Data;
using CourseAPI.Models;

namespace CourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/courses
        [HttpGet]
        public IActionResult get()
        {
            var courses = _context.Courses.ToList();

            if (courses.Count == 0)
            {
                return NotFound();
            }

            return Ok(courses);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult getById(int id)
        {
            var course = _context.Courses.Find(id);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        // GET BY NAME
        [HttpGet("name/{name}")]
        public IActionResult couseByName(string name)
        {
            var course = _context.Courses
                .FirstOrDefault(c => c.Name == name);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        // POST
        [HttpPost]
        public IActionResult post(Course course)
        {
            if (course == null)
            {
                return BadRequest();
            }

            _context.Courses.Add(course);
            _context.SaveChanges();

            return StatusCode(201);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult put(int id, Course course)
        {
            if (id != course.Id)
            {
                return BadRequest();
            }

            var existingCourse = _context.Courses.Find(id);

            if (existingCourse == null)
            {
                return NotFound();
            }

            existingCourse.Name = course.Name;
            existingCourse.Duration = course.Duration;
            existingCourse.Instructor = course.Instructor;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult deleteCourse(int id)
        {
            var course = _context.Courses.Find(id);

            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return Ok(_context.Courses.ToList());
        }
    }
}