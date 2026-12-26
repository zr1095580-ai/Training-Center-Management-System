using System.ComponentModel.DataAnnotations;
namespace TrainingCenter.Api;
public class LoginDto { [Required,EmailAddress] public string Email {get;set;}=""; [Required,MinLength(6)] public string Password {get;set;}=""; }
public class RegisterDto:LoginDto {} public record AuthResponseDto(string Token,DateTime Expiration);
