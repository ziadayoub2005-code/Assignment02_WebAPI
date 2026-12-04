using System.Text.Json;
using System.Text.Json.Serialization;
using BanhaTask02.Data.DbContexts;
using BanhaTask02.DTOs;
using BanhaTask02.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BanhaTask02.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Department
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Department> departments = _context.Departments
                .Include(d => d.Courses)
                .ToList();

            return Ok(departments);
        }

        // GET: api/Department/1
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            Department? dept = _context.Departments
                .Include(d => d.Courses)
                .FirstOrDefault(d => d.stID == id);

            if (dept == null)
            {
                return NotFound();
            }

            return Ok(dept);
        }

        // Way 1: Customize Serialization Options
        // GET: api/Department/CoursesCountBySerialization
        [HttpGet("CoursesCountBySerialization")]
        public IActionResult GetCoursesCountBySerialization()
        {
            List<Department> departments = _context.Departments
                .Include(d => d.Courses)
                .ToList();

            var data = departments.Select(d => new
            {
                DepartmentName = d.Name,
                CoursesCount = d.Courses.Count
            });

            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);
            return Content(json, "application/json");
        }

        // Way 2: Using DTO
        // GET: api/Department/CoursesCountByDTO
        [HttpGet("CoursesCountByDTO")]
        public IActionResult GetCoursesCountByDTO()
        {
            List<Department> departments = _context.Departments
                .Include(d => d.Courses)
                .ToList();

            List<DeptCourseCountDTO> result = new List<DeptCourseCountDTO>();

            foreach (var dept in departments)
            {
                DeptCourseCountDTO dto = new DeptCourseCountDTO
                {
                    DepartmentName = dept.Name,
                    CoursesCount = dept.Courses.Count
                };
                result.Add(dto);
            }

            return Ok(result);
        }

        // POST: api/Department
        [HttpPost]
        public IActionResult Add(Department dept)
        {
            _context.Departments.Add(dept);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = dept.stID }, dept);
        }

        // PUT: api/Department/1
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Department updatedDept)
        {
            Department? existingDept = _context.Departments.FirstOrDefault(d => d.stID == id);
            if (existingDept == null)
            {
                return NotFound();
            }

            existingDept.Name = updatedDept.Name;
            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/Department/1
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            Department? dept = _context.Departments.FirstOrDefault(d => d.stID == id);
            if (dept == null)
            {
                return NotFound();
            }

            _context.Departments.Remove(dept);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
