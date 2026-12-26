using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
namespace TrainingCenter.Api;
public class AuthService(TrainingCenterDbContext db,IConfiguration config){
private readonly PasswordHasher<User> hasher=new();
public bool Register(RegisterDto d){var email=d.Email.Trim().ToLowerInvariant();if(db.Users.Any(u=>u.Email==email))return false;var u=new User{Email=email};u.PasswordHash=hasher.HashPassword(u,d.Password);db.Users.Add(u);db.SaveChanges();return true;}
public AuthResponseDto? Login(LoginDto d){var u=db.Users.SingleOrDefault(x=>x.Email==d.Email.Trim().ToLowerInvariant());if(u==null||hasher.VerifyHashedPassword(u,u.PasswordHash,d.Password)==PasswordVerificationResult.Failed)return null;var exp=DateTime.UtcNow.AddMinutes(config.GetValue<int>("Jwt:ExpirationMinutes"));var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],new[]{new Claim(JwtRegisteredClaimNames.Sub,u.Id.ToString()),new Claim(JwtRegisteredClaimNames.Email,u.Email)},expires:exp,signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),SecurityAlgorithms.HmacSha256));return new(new JwtSecurityTokenHandler().WriteToken(token),exp);}
}
