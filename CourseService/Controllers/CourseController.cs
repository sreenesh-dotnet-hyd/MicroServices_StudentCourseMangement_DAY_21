using CourseService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Controllers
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
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetAllCourses()
        {
            return await _context.Courses.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourseById(int id) {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) { return NotFound(); }
            return Ok(course);
        }


        [HttpPost]
        public async Task<ActionResult> AddCourse(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetCourseById", new { id = course.Id }, course);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCourse(int id)
        {
            var Course = await _context.Courses.FindAsync(id);
            if (Course == null)
            {
                return NotFound();
            }
            _context.Courses.Remove(Course);
            await _context.SaveChangesAsync();
            return NoContent();

        }

        [HttpPut]
        public async Task<ActionResult> UpdateCourse(Course course)
        {
            var TargetCourse = await _context.Courses.FirstOrDefaultAsync(x => x.Id == course.Id);
            if (TargetCourse == null)
            {
                return NotFound();
            }
            TargetCourse.Title = course.Title;
            TargetCourse.Instructor = course.Instructor;
            TargetCourse.Credits = course.Credits;
            await _context.SaveChangesAsync();
            return NoContent();
        }


    }
}
