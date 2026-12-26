using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace TrainingCenter.Api;
[ApiController,Route("api/[controller]")]
public class EnrollmentsController(TrainingCenterDbContext db,EnrollmentService service):ControllerBase {
[Authorize,HttpPost] public IActionResult Create(CreateEnrollmentDto d){var result=service.Create(d);return StatusCode(result.Code,result.Data is null?(object)new {message=result.Message}:result.Data);}
[Authorize,HttpPut("{id}/cancel")] public IActionResult Cancel(int id)=>service.Cancel(id)?NoContent():NotFound();
[HttpGet("student/{id}")] public IActionResult Student(int id){if(!db.Students.Any(s=>s.Id==id))return NotFound();return Ok((from e in db.Enrollments join c in db.Courses on e.CourseId equals c.Id where e.StudentId==id select new StudentCourseDto(e.Id,c.Id,c.Title,e.Status)).ToList());}
[HttpGet("course/{id}")] public IActionResult Course(int id){if(!db.Courses.Any(c=>c.Id==id))return NotFound();return Ok((from e in db.Enrollments join s in db.Students on e.StudentId equals s.Id where e.CourseId==id select new CourseStudentDto(e.Id,s.Id,s.Name,e.Status)).ToList());}
}
