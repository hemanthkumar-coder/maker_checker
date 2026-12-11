using Maker_Checker_Impl.Data.Context;
using Maker_Checker_Impl.DTO.RoleActivity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Maker_Checker_Impl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleActivityController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public RoleActivityController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{roleId}")]
        public async Task<IActionResult> GetRoleActivities(int roleId)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == roleId);
            if(role == null)
            {
                return NotFound("Role Not Found");
            }

            var roleActivities = await _context.RoleActivities
                .Where(ra => ra.RoleId == role.Id && ra.IsEnabled).Select(ra => new GetRoleActivityDTO
                {
                    Id = ra.ActivityId,
                    Name = ra.Activity.Name,
                    ParentId = ra.Activity.ParentId
                }).ToListAsync();
            return Ok(roleActivities);

        }

    }
}
