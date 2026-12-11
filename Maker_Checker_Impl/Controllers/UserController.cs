using Maker_Checker_Impl.Data.Context;
using Maker_Checker_Impl.Data.Models;
using Maker_Checker_Impl.DTO.Activity;
using Maker_Checker_Impl.DTO.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Maker_Checker_Impl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("/all")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.AsNoTracking().ToListAsync();
            return Ok(users);
        }


        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] UserAddRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelState.Values
                                    .SelectMany(e => e.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .FirstOrDefault();

                return BadRequest(errorMessage);
            }


            //Check if Role with roleId Exists
            var IsRoleExists = await _context.Roles.AnyAsync(r => r.Id == request.RoleId);
            if (!IsRoleExists)
            {
                return BadRequest("The Role You Requested Doesnot exist");
            }

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                RoleId = request.RoleId
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return Ok("User Add Success");

        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserDetails(int userId)
        {
            var user = await _context.Users
                .Include(u=>u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if(user == null)
            {
                return NotFound("User Not Found");
            }

            var userRoleId = user.RoleId;
            var userRoleActivities = await _context.RoleActivities
                        .Where(ra => ra.RoleId == userRoleId && ra.Activity.ParentId == null)
                        .Select(ra => new ActivityDisplayDTO
                        {
                            Id = ra.ActivityId,
                            Name = ra.Activity.Name,
                            ParentId = ra.Activity.ParentId,
                            IsEnabled = ra.IsEnabled,
                            ChildActivities = _context.RoleActivities
                                        .Where(child => child.RoleId == userRoleId && child.Activity.ParentId == ra.ActivityId)
                                        .Select(child => new ActivityDisplayDTO
                                        {
                                            Id = child.ActivityId,
                                            Name = child.Activity.Name,
                                            ParentId = child.Activity.ParentId,
                                            IsEnabled = child.IsEnabled
                                        })
                                        .ToList()
                        }).ToListAsync();
            var userDetails = new UserDetailsDTO
            {
                Id = user.Id,
                Name = user.Name,
                RoleName = user.Role.Name,
                Email = user.Email,
                Activities = userRoleActivities
            };
            return Ok(userDetails);
        }
    }
}
