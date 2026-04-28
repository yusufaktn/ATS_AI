using ATS_AI.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATS_AI.Controllers.Candidate
{
    [Authorize(Roles = "Candidate")]
    public class CandidateDashboardController : Controller
    {
        private readonly MyContext _context;

        public CandidateDashboardController(MyContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.AppUserId == userId);

            ViewBag.TotalApplications = 0;
            ViewBag.TotalJobs = await _context.Jobs
                .Where(j => !j.IsDeleted && j.Status)
                .CountAsync();

            if (candidate != null)
            {
                ViewBag.TotalApplications = await _context.Applications
                    .Where(a => a.CandidateId == candidate.Id)
                    .CountAsync();
            }

            return View();
        }
    }
}
