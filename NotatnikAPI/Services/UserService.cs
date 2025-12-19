using Microsoft.EntityFrameworkCore;
using NotatnikAPI.DTOs;
using NotatnikAPI.Data;
using NotatnikAPI.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System;
using Microsoft.Extensions.Configuration; 
using System.Threading.Tasks;
using System.Linq;

namespace NotatnikAPI.Services
{
    
    public interface IUserService
    {
        Task<User?> Register(string email, string password); 
        Task<string?> Authenticate(string email, string password); 
    }

    public class UserService : IUserService
    {
        private readonly NoteDbContext _context;
        private readonly IConfiguration _config; 

        
        public UserService(NoteDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config; // Zapisujemy
        }

        
        public async Task<User?> Register(string email, string password)
        {
            var emailLower = email.ToLower();

            if (await _context.Users.AnyAsync(u => u.Email == emailLower))
            {
                return null; 
            }

            var newUser = new User
            {
                Email = emailLower,
                PasswordHash = password
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        
        public async Task<string?> Authenticate(string email, string password)
        {
            var lowerCaseEmail = email.ToLower();

            var user = await _context.Users
                             .Where(u => u.Email == lowerCaseEmail)
                             .FirstOrDefaultAsync();

            
            if (user == null || user.PasswordHash != password)
            {
                return null; 
            }

            return GenerateJwtToken(user);
        }

        private string GenerateJwtToken(User user)
        {
            
            var SecretKey = _config.GetSection("JwtSettings:Secret").Value;

            
            var key = Encoding.ASCII.GetBytes(SecretKey!);
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email)
                }),

                
                Expires = DateTime.UtcNow.AddDays(7),

                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}