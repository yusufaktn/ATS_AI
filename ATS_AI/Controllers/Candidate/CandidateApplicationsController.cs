using ATS_AI.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATS_AI.Controllers.Candidate
{
    [Authorize(Roles = "Candidate")]
    public class CandidateApplicationsController : Controller
    {
        private readonly MyContext _context;

        public CandidateApplicationsController(MyContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.AppUserId == userId);

            if (candidate == null)
            {
                return View(new List<ATS_AI.Models.Application>());
            }

            var applications = await _context.Applications
                .Include(a => a.Jobs)
                    .ThenInclude(j => j.Employer)
                        .ThenInclude(e => e.AppUser)
                .Include(a => a.Jobs)
                    .ThenInclude(j => j.JobSkills)
                        .ThenInclude(js => js.Skill)
                .Where(a => a.CandidateId == candidate.Id)
                .OrderByDescending(a => a.CreateDate)
                .ToListAsync();

            return View(applications);
        }
    }
}
