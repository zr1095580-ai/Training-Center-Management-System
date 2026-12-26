using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace TrainingCenter.Api;
[ApiController,Route("api/[controller]")]
public class InstructorsController(TrainingCenterDbContext db):ControllerBase {
private InstructorResponseDto Map(Instructor x)=>new InstructorResponseDto(x.Id,x.Name, x.Email, x.Specialization);
[HttpGet] public IActionResult GetAll() { var q=db.Instructors.AsQueryable(); return Ok(q.ToList().Select(Map)); }
[HttpGet("{id}")] public IActionResult Get(int id) {var x=db.Instructors.Find(id);if(x==null)return NotFound(); return Ok(Map(x)); }
[Authorize,HttpPost] public IActionResult Create(CreateInstructorDto d) {  var x=new Instructor(); x.Name=d.Name; x.Email=d.Email; x.Specialization=d.Specialization; db.Instructors.Add(x);db.SaveChanges();return CreatedAtAction(nameof(Get),new {id=x.Id},Map(x));}
[Authorize,HttpPut("{id}")] public IActionResult Update(int id,UpdateInstructorDto d) { var x=db.Instructors.Find(id);if(x==null)return NotFound();   x.Name=d.Name; x.Email=d.Email; x.Specialization=d.Specialization; db.SaveChanges();return Ok(Map(x));}
[Authorize,HttpDelete("{id}")] public IActionResult Delete(int id) {var x=db.Instructors.Find(id);if(x==null)return NotFound();if(db.Courses.Any(e=>e.InstructorId==id))return Conflict(new {message="Cannot delete linked data"});db.Instructors.Remove(x);db.SaveChanges();return NoContent();}

}
