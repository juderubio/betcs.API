using betcs.Data;
using betcs.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using betcs.Models;
using Microsoft.AspNetCore.Authorization;

namespace betcs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly BetcsDbContext _context;

        public UsersController(BetcsDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpGet("GetUsers")]
        public async Task<ActionResult<List<UserDto>>> GetUsers()
        {
            var users = await _context.Users
                .Include(x => x.Role)
                .Select(user => new UserDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    MiddleName = user.MiddleName,
                    LastName = user.LastName,
                    Phone = user.Phone,
                    Role = user.Role.RoleName,
                    DateModified = user.DateModified,
                    ModifiedBy = user.ModifiedBy,
                    IsActive = user.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Username == dto.Username ||
                    x.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest("Username or email already exists.");
            }

            var role = await _context.Roles
                .FirstOrDefaultAsync(x =>
                    x.RoleId == dto.RoleId &&
                    x.IsActive);

            if (role == null)
            {
                return BadRequest("Invalid role.");
            }

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FirstName = dto.FirstName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                Phone = dto.Phone,
                RoleId = dto.RoleId,
                DateModified = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Phone = user.Phone,
                Role = role.RoleName,
                DateModified = user.DateModified,
                ModifiedBy = user.ModifiedBy,
                IsActive = user.IsActive
            };

            return Ok(result);
        }
    }
}