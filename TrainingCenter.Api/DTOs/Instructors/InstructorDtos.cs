using System.ComponentModel.DataAnnotations;
namespace TrainingCenter.Api;
public class CreateInstructorDto {
[Required] public string Name {get;set;} = string.Empty;
[Required,EmailAddress] public string Email {get;set;} = string.Empty;
[Required] public string Specialization {get;set;} = string.Empty;
}
public class UpdateInstructorDto : CreateInstructorDto {}
public record InstructorResponseDto(int Id, string Name, string Email, string Specialization);
