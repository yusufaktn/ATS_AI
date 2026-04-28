using ATS_AI.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ATS_AI.Controllers.Employer
{
    public class ApplicationController : Controller
    {
        private readonly MyContext _context;

        public ApplicationController(MyContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var application = await _context.Applications
                .Include(x => x.Jobs)
                    .ThenInclude(x => x.Employer)
                        .ThenInclude(x => x.AppUser)
                .Include(x => x.Candidate)
                    .ThenInclude(x => x.AppUser)
                .Where(x => x.Jobs.Employer.AppUser.Id == userid)
                .OrderByDescending(x => x.AI_Score)
                .ToListAsync();

            return View(application);
        }
    }
}
