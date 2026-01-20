using Dev1proj.Data;
using Dev1proj.Dtos;
using Dev1proj.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dev1proj.Controllers
{
    [Route("api/availability")]
    [ApiController]
    public class AvailabilityController : ControllerBase
    {
        private readonly WorkforceDbContext _context;
        public AvailabilityController(WorkforceDbContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpGet]
        public IActionResult GetAvailability()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var data = _context.Availabilities
                .Where(a => a.UserId == userId)
                .ToList();
            return Ok(data);
        }
        [Authorize]
        [HttpPost]
        public IActionResult SaveAvailability(List<AvailabilityDto> dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var existing = _context.Availabilities
                .Where(a => a.UserId == userId);
            _context.Availabilities.RemoveRange(existing);
            foreach (var item in dto)
            {
                _context.Availabilities.Add(new Availability
                {
                    UserId = userId,
                    Day = item.Day,
                    StartTime = item.StartTime,
                    EndTime = item.EndTime,
                    IsAvailable = item.IsAvailable
                });
            }
            _context.SaveChanges();
            return Ok("Availability saved");
        }
    }

}

