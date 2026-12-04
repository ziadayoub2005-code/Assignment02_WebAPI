using BanhaTask02.Data.DbContexts;
using BanhaTask02.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BanhaTask02.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Course
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Course> courses = _context.Courses
                .Include(c => c.Department)
                .ToList();

            return Ok(courses);
        }

        // GET: api/Course/1
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            Course? course = _context.Courses
                .Include(c => c.Department)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        // POST: api/Course
        [HttpPost]
        public IActionResult Add(Course course)
        {
            bool deptExists = _context.Departments.Any(d => d.stID == course.DeptId);
            if (!deptExists)
            {
                return BadRequest("Department not found.");
            }

            _context.Courses.Add(course);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }

        // PUT: api/Course/1
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Course updatedCourse)
        {
            Course? existingCourse = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (existingCourse == null)
            {
                return NotFound();
            }

            bool deptExists = _context.Departments.Any(d => d.stID == updatedCourse.DeptId);
            if (!deptExists)
            {
                return BadRequest("Department not found.");
            }

            existingCourse.Name = updatedCourse.Name;
            existingCourse.Description = updatedCourse.Description;
            existingCourse.Duration = updatedCourse.Duration;
            existingCourse.DeptId = updatedCourse.DeptId;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/Course/1
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            Course? course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
