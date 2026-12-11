using Maker_Checker_Impl.Data.Context;
using Maker_Checker_Impl.Data.Models;
using Maker_Checker_Impl.DTO.Activity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Maker_Checker_Impl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ActivityController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateActivity([FromBody] AddActivityDTO activityDto)
        {
            var activity = new Activity
            {
                Name = activityDto.Name,
                ParentId = activityDto.ParentId
            };
            _context.Activities.Add(activity);
            _context.SaveChanges();
            return Ok(activity);
        }

        [HttpGet]
        public async Task<IActionResult> GetActivities()
        {
            var activities = await _context.Activities
                            .AsNoTracking()
                            .Where(a => a.ParentId == null)
                            .Select(a => new ActivitiesResponseDTO
                            {
                                ActivityId = a.Id,
                                ActivityName = a.Name,
                                ParentActivityId = a.ParentId,
                                ChildActivities = _context.Activities
                                        .Where(child => child.ParentId == a.Id)
                                        .Select(child => new ActivitiesResponseDTO
                                        {
                                            ActivityId = child.Id,
                                            ActivityName = child.Name,
                                            ParentActivityId = child.ParentId
                                        }).ToList()
                            }).ToListAsync();
                            
            return Ok(activities);
        }
        [HttpGet]
        [Route("/{activityId}")]
        public async Task<IActionResult> GetActivityWithChildren(int activityId)
        {
            var activityResponse = await _context.Activities
                                .Where(a => a.Id == activityId && a.ParentId == null)
                                .Select(a => new ActivityResponseDTO
                                {
                                    ActivityId = a.Id,
                                    ActivityName = a.Name,
                                    ParentActivityId = a.ParentId,
                                    Children = _context.Activities
                                                .Where(c => c.ParentId == a.Id)
                                                .Select(c => new ActivityResponseDTO
                                                {
                                                    ActivityId = c.Id,
                                                    ParentActivityId = c.ParentId,
                                                    ActivityName = c.Name
                                                }).ToList()
                                })
                                .FirstOrDefaultAsync();
            return Ok(activityResponse);
        }
    }
}
