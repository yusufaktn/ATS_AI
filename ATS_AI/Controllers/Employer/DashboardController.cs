using ATS_AI.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATS_AI.Controllers.Employer
{
    [Authorize(Roles = "Employer")]
    public class DashboardController : Controller
    {
        private readonly MyContext _myContext;

        public DashboardController(MyContext myContext)
        {
            _myContext = myContext;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var employer = await _myContext.Employers
                .FirstOrDefaultAsync(e => e.AppUserId == userId);

            if (employer != null)
            {
                ViewBag.ActiveJobs = await _myContext.Jobs
                    .Where(j => j.EmployerId == employer.Id && !j.IsDeleted && j.Status)
                    .CountAsync();

                ViewBag.TotalApplications = await _myContext.Applications
                    .Include(a => a.Jobs)
                    .Where(a => a.Jobs.EmployerId == employer.Id)
                    .CountAsync();
            }
            else
            {
                ViewBag.ActiveJobs = 0;
                ViewBag.TotalApplications = 0;
            }

            return View();
        }
    }
}
