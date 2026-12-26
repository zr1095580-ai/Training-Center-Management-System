using Microsoft.AspNetCore.Mvc;
namespace TrainingCenter.Api;
[ApiController,Route("api/[controller]")]
public class AuthController(AuthService service):ControllerBase {
[HttpPost("register")] public IActionResult Register(RegisterDto d)=>service.Register(d)? Ok(new {message="Account created"}):Conflict(new {message="Email already registered"});
[HttpPost("login")] public IActionResult Login(LoginDto d){var result=service.Login(d);return result==null?Unauthorized(new {message="Invalid credentials"}):Ok(result);}
}
