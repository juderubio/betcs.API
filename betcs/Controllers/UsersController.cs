using betcs.Data;
using betcs.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using betcs.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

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
                .AsNoTracking()
                .Include(x => x.Role)
                .OrderByDescending(x => x.DateModified)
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
                    ModifiedByFirstName = user.ModifiedBy.HasValue
                        ? _context.Users
                            .Where(x => x.UserId == user.ModifiedBy.Value)
                            .Select(x => x.FirstName)
                            .FirstOrDefault()
                        : null,

                    ModifiedByLastName = user.ModifiedBy.HasValue
                        ? _context.Users
                            .Where(x => x.UserId == user.ModifiedBy.Value)
                            .Select(x => x.LastName)
                            .FirstOrDefault()
                        : null,

                    IsActive = user.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var currentUserIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(currentUserIdValue, out var currentUserId))
            {
                return Unauthorized();
            }

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x => x.UserId == currentUserId);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var username = dto.Username.Trim();
            var email = dto.Email.Trim();

            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Username.ToLower() == username.ToLower() ||
                    x.Email.ToLower() == email.ToLower());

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
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FirstName = dto.FirstName.Trim(),
                MiddleName = string.IsNullOrWhiteSpace(dto.MiddleName)
                    ? null
                    : dto.MiddleName.Trim(),

                LastName = dto.LastName.Trim(),
                Phone = string.IsNullOrWhiteSpace(dto.Phone)
                    ? null
                    : dto.Phone.Trim(),
                RoleId = dto.RoleId,
                DateModified = DateTime.UtcNow,
                ModifiedBy = currentUserId,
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
                ModifiedByFirstName = currentUser.FirstName,
                ModifiedByLastName = currentUser.LastName,
                IsActive = user.IsActive
            };

            return Ok(result);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("EditUser/{userId}")]
        public async Task<IActionResult> EditUser(int userId, EditUserDto dto)
        {
            var currentUserIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(currentUserIdValue, out var currentUserId))
            {
                return Unauthorized();
            }

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserId == currentUserId
                );

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId
                );

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var username = dto.Username.Trim();
            var email = dto.Email.Trim();

            var duplicateUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserId != userId &&
                    (
                        x.Username.ToLower() == username.ToLower() ||
                        x.Email.ToLower() == email.ToLower()
                    )
                );

            if (duplicateUser != null)
            {
                return BadRequest(
                    "Username or email already exists."
                );
            }

            var role = await _context.Roles
                .FirstOrDefaultAsync(x =>
                    x.RoleId == dto.RoleId &&
                    x.IsActive
                );

            if (role == null)
            {
                return BadRequest("Invalid role.");
            }

            user.Username = username;
            user.Email = email;
            user.FirstName = dto.FirstName.Trim();
            user.MiddleName = string.IsNullOrWhiteSpace(dto.MiddleName) ? null : dto.MiddleName.Trim();
            user.LastName = dto.LastName.Trim();
            user.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
            user.RoleId = dto.RoleId;
            user.DateModified = DateTime.UtcNow;
            user.ModifiedBy = currentUserId;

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
                ModifiedByFirstName = currentUser.FirstName,
                ModifiedByLastName = currentUser.LastName,
                IsActive = user.IsActive
            };

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("ResetPassword/{userId}")]
        public async Task<IActionResult> ResetPassword(int userId, ResetPasswordDto dto)
        {
            var currentUserIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(currentUserIdValue, out var currentUserId))
            {
                return Unauthorized();
            }

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserId == currentUserId
                );

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId
                );

            if (user == null)
            {
                return NotFound("User not found.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.ModifiedBy = currentUserId;
            user.DateModified = DateTime.UtcNow;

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
                Role = await _context.Roles
                    .Where(x => x.RoleId == user.RoleId)
                    .Select(x => x.RoleName)
                    .FirstAsync(),
                DateModified = user.DateModified,
                ModifiedBy = user.ModifiedBy,
                ModifiedByFirstName = currentUser.FirstName,
                ModifiedByLastName = currentUser.LastName,
                IsActive = user.IsActive
            };

            return Ok(result);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("ToggleUserStatus/{userId}")]
        public async Task<IActionResult> ToggleUserStatus(int userId)
        {
            var currentUserIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(currentUserIdValue, out var currentUserId))
            {
                return Unauthorized();
            }

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserId == currentUserId
                );

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId
                );

            if (user == null)
            {
                return NotFound("User not found.");
            }

            user.IsActive = !user.IsActive;
            user.ModifiedBy = currentUserId;
            user.DateModified = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var role = await _context.Roles
                .FirstOrDefaultAsync(x =>
                    x.RoleId == user.RoleId
                );

            if (role == null)
            {
                return BadRequest("Invalid role.");
            }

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
                ModifiedByFirstName = currentUser.FirstName,
                ModifiedByLastName = currentUser.LastName,
                IsActive = user.IsActive
            };
            return Ok(result);
        }


    }
}