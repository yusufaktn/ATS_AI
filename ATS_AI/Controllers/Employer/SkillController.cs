using ATS_AI.Context;
using ATS_AI.DTOs;
using ATS_AI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATS_AI.Controllers.Employer
{
    [Authorize(Roles = "Employer")]
    public class SkillController : Controller
    {
        private readonly MyContext _myContext;

        public SkillController(MyContext myContext)
        {
            _myContext = myContext;
        }

        public async Task<IActionResult> Index()
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var employer = await _myContext.Employers.Include(x => x.AppUser).Where(x => x.AppUserId == userid).FirstOrDefaultAsync();
            var skills = await _myContext.Skills.OrderBy(s => s.Name).Where(x=>x.EmployerId==employer.Id || x.EmployerId==null).ToListAsync();
            return View(skills);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSkillDto createSkillDto, string returnUrl = null)
        {
            var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var employer = await _myContext.Employers.Include(x => x.AppUser).Where(x => x.AppUserId == userid).FirstOrDefaultAsync();
            if (string.IsNullOrWhiteSpace(createSkillDto.Name))
            {
                TempData["Error"] = "Yetenek adı boş olamaz.";
                return RedirectToSafe(returnUrl, "Index");
            }

            var alreadyExists = await _myContext.Skills
                .AnyAsync(s => s.Name.ToLower() == createSkillDto.Name.Trim().ToLower());

            if (alreadyExists)
            {
                TempData["Error"] = "Bu yetenek zaten mevcut.";
                return RedirectToSafe(returnUrl, "Index");
            }

            var skill = new Skill
            {
                Name = createSkillDto.Name.Trim(),
                Category = createSkillDto.Category,
                EmployerId = employer.Id

            };

            await _myContext.Skills.AddAsync(skill);
            await _myContext.SaveChangesAsync();

            TempData["Success"] = "Yetenek başarıyla eklendi.";
            return RedirectToSafe(returnUrl, "Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var skill = await _myContext.Skills.FindAsync(id);
            if (skill != null)
            {
                _myContext.Skills.Remove(skill);
                await _myContext.SaveChangesAsync();
                TempData["Success"] = "Yetenek silindi.";
            }
            return RedirectToAction("Index");
        }

        private IActionResult RedirectToSafe(string returnUrl, string fallbackAction)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(fallbackAction);
        }
    }
}
