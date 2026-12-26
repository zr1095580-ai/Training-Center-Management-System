using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace TrainingCenter.Api;
[ApiController,Route("api/[controller]")]
public class StudentsController(TrainingCenterDbContext db):ControllerBase {
private StudentResponseDto Map(Student x)=>new StudentResponseDto(x.Id,x.Name, x.Email, x.Age, x.Major, x.Phone);
[HttpGet] public IActionResult GetAll([FromQuery]string? name,[FromQuery]string? major) { var q=db.Students.AsQueryable(); if(!string.IsNullOrWhiteSpace(name)) q=q.Where(x=>x.Name.ToLower().Contains(name.ToLower())); if(!string.IsNullOrWhiteSpace(major)) q=q.Where(x=>x.Major.ToLower()==major.ToLower()); return Ok(q.ToList().Select(Map)); }
[HttpGet("{id}")] public IActionResult Get(int id) {var x=db.Students.Find(id);if(x==null)return NotFound(); return Ok(Map(x)); }
[Authorize,HttpPost] public IActionResult Create(CreateStudentDto d) {  var x=new Student(); x.Name=d.Name; x.Email=d.Email; x.Age=d.Age; x.Major=d.Major; x.Phone=d.Phone; db.Students.Add(x);db.SaveChanges();return CreatedAtAction(nameof(Get),new {id=x.Id},Map(x));}
[Authorize,HttpPut("{id}")] public IActionResult Update(int id,UpdateStudentDto d) { var x=db.Students.Find(id);if(x==null)return NotFound();   x.Name=d.Name; x.Email=d.Email; x.Age=d.Age; x.Major=d.Major; x.Phone=d.Phone; db.SaveChanges();return Ok(Map(x));}
[Authorize,HttpDelete("{id}")] public IActionResult Delete(int id) {var x=db.Students.Find(id);if(x==null)return NotFound();if(db.Enrollments.Any(e=>e.StudentId==id))return Conflict(new {message="Cannot delete linked data"});db.Students.Remove(x);db.SaveChanges();return NoContent();}

}
