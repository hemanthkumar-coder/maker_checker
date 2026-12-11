using Maker_Checker_Impl.Data.Context;
using Maker_Checker_Impl.Data.Models;
using Maker_Checker_Impl.DTO.Role;
using Maker_Checker_Impl.DTO.RoleActivity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Maker_Checker_Impl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpPost("add")]
        
        public async Task<IActionResult> AddRole([FromBody] AddRoleRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelState.Values
                    .SelectMany(e => e.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();

                return BadRequest(errorMessage);
            }

            var requestedActivityIds = request.ActivityIds?
                .Distinct()
                .ToList() ?? new List<int>();

            // Get only valid requested activities.
            var activities = await _context.Activities
                .Select(a => new
                {
                    a.Id,
                    a.ParentId
                })
                .ToListAsync();

            var validRequestedIds = requestedActivityIds
                .Intersect(activities.Select(a => a.Id))
                .ToHashSet();

            // Identify explicitly requested parents.
            var requestedParentIds = activities
                .Where(a => validRequestedIds.Contains(a.Id)
                            && a.ParentId == null)
                .Select(a => a.Id)
                .ToList();

            // Get children of explicitly requested parents.
            var childActivityIds = activities
                .Where(a => a.ParentId.HasValue
                            && requestedParentIds.Contains(a.ParentId.Value))
                .Select(a => a.Id);

            // Get parents of requested children.
            var parentActivityIds = activities
                .Where(a => validRequestedIds.Contains(a.Id)
                            && a.ParentId.HasValue)
                .Select(a => a.ParentId!.Value);

            // Construct final activity IDs.
            var activityIdsToAdd = validRequestedIds
                .Concat(parentActivityIds)
                .Concat(childActivityIds)
                .Distinct()
                .ToList();

            var role = new Role
            {
                Name = request.Name
            };

            var roleActivities = activityIdsToAdd.Select(id => new RoleActivity
            {
                Role = role,
                ActivityId = id,
                IsEnabled = true
            }).ToList();

            await _context.Roles.AddAsync(role);
            await _context.RoleActivities.AddRangeAsync(roleActivities);

            await _context.SaveChangesAsync();

            return Ok("Role Add Success");
        }


        [HttpPost("edit")]
        public async Task<IActionResult> EditRole([FromBody] EditRoleRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelState.Values
                                    .SelectMany(e => e.Errors)
                                    .SelectMany(e => e.ErrorMessage)
                                    .FirstOrDefault();

                return BadRequest(errorMessage);
            }


            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId);
            if(role == null)
            {
                return NotFound("Role not Found");
            }

            role.Name = request.Name;
            if(request.ActivityIds != null && request.ActivityIds.Count() > 0)
            {
                var isActivitesUpdated = await UpdateRoleActivities(request.RoleId, request.ActivityIds);
                if (!isActivitesUpdated)
                {
                    return BadRequest("Failed to Update role Activities");
                }
                return Ok("Role Update Success");
            }

            await _context.SaveChangesAsync();
            return Ok("Role Update Success");
        }




        private async Task<bool> UpdateRoleActivities(
            int roleId,
            IEnumerable<int> activityIds)
        {
            var requestedIds = activityIds
                .Distinct()
                .ToList();

            // 1. Retrieve activities.
            var activities = await _context.Activities
                .Select(a => new
                {
                    a.Id,
                    a.ParentId
                })
                .ToListAsync();

            // 2. Keep only valid requested IDs.
            var validRequestedIds = requestedIds
                .Intersect(activities.Select(a => a.Id))
                .ToHashSet();

            // 3. Identify explicitly requested parents.
            var requestedParentIds = activities
                .Where(a => validRequestedIds.Contains(a.Id)
                            && a.ParentId == null)
                .Select(a => a.Id)
                .ToList();

            // 4. Identify parents whose children were selected.
            var parentIdsWithSelectedChildren = activities
                .Where(a => validRequestedIds.Contains(a.Id)
                            && a.ParentId.HasValue)
                .Select(a => a.ParentId!.Value)
                .ToHashSet();

            // 5. Get children only when no child of that parent was selected.
            var childActivityIds = activities
                .Where(a => a.ParentId.HasValue
                            && requestedParentIds.Contains(a.ParentId.Value)
                            && !parentIdsWithSelectedChildren.Contains(a.ParentId.Value))
                .Select(a => a.Id);

            // 6. Get parents of requested children.
            var parentActivityIds = activities
                .Where(a => validRequestedIds.Contains(a.Id)
                            && a.ParentId.HasValue)
                .Select(a => a.ParentId!.Value);

            // 7. Construct final activity IDs.
            var validActivityIds = validRequestedIds
                .Concat(parentActivityIds)
                .Concat(childActivityIds)
                .Distinct()
                .ToHashSet();

            // 8. Get existing role mappings.
            var existingMappings = await _context.RoleActivities
                .Where(ra => ra.RoleId == roleId)
                .ToListAsync();

            var existingIds = existingMappings
                .Select(ra => ra.ActivityId)
                .ToHashSet();

            // 9. Enable selected and disable unselected activities.
            foreach (var mapping in existingMappings)
            {
                mapping.IsEnabled = validActivityIds.Contains(mapping.ActivityId);
            }

            // 10. Add missing mappings.
            var activitiesToAdd = validActivityIds
                .Where(id => !existingIds.Contains(id))
                .Select(id => new RoleActivity
                {
                    RoleId = roleId,
                    ActivityId = id,
                    IsEnabled = true
                })
                .ToList();

            await _context.RoleActivities.AddRangeAsync(activitiesToAdd);

            await _context.SaveChangesAsync();

            return true;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _context.Roles.Select(r => new GetAllRolesDTO
            {
                RoleId = r.Id,
                RoleName = r.Name
            }).ToListAsync();

            return Ok(roles);
        }



    }
}
