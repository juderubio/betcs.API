using betcs.Data;
using betcs.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace betcs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly BetcsDbContext _context;

        public RolesController(BetcsDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetRoles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _context.Roles
                .Where(x => x.IsActive)
                .Select(x => new RoleDto
                {
                    RoleId = x.RoleId,
                    RoleName = x.RoleName
                })
                .OrderBy(x => x.RoleName)
                .ToListAsync();

            return Ok(roles);
        }
    }
}