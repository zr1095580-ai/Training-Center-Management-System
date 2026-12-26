using System.ComponentModel.DataAnnotations;
namespace TrainingCenter.Api;
public class CreateCourseDto {
[Required] public string Title {get;set;} = string.Empty;
[Required] public string Description {get;set;} = string.Empty;
[Range(1,int.MaxValue)] public int Capacity {get;set;}
 public DateTime StartDate {get;set;}
 public DateTime EndDate {get;set;}
 public int? InstructorId {get;set;}
}
public class UpdateCourseDto : CreateCourseDto {}
public record CourseResponseDto(int Id, string Title, string Description, int Capacity, DateTime StartDate, DateTime EndDate, int? InstructorId, string? InstructorName);
