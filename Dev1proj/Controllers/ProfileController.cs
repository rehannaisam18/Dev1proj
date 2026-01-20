using Dev1proj.Data;
using Dev1proj.Dtos;
using Dev1proj.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Dev1proj.Controllers
{
    [Route("api/profile")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly WorkforceDbContext _context;
        public ProfileController(WorkforceDbContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpGet]
        public IActionResult GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var profile = _context.EmployeeProfiles
                .FirstOrDefault(p => p.UserId == userId);
            return Ok(profile);
        }
        [Authorize]
        [HttpPost]
        public IActionResult SaveProfile(EmployeeProfileDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var profile = _context.EmployeeProfiles.FirstOrDefault(p => p.UserId == userId);
            if (profile == null)
            {
                profile = new EmployeeProfile
                {
                    UserId = userId
                };
                _context.EmployeeProfiles.Add(profile);
            }
            profile.FullName = dto.FullName;
            profile.Department = dto.Department;
            profile.Designation = dto.Designation;
            profile.MaxWeeklyHours = dto.MaxWeeklyHours;
            _context.SaveChanges();
            return Ok("Profile saved");

        }
    }
}
