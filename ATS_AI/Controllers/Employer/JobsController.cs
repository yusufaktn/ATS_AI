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
    public class JobsController : Controller
    {
        private readonly MyContext _mycontext;

        public JobsController(MyContext mycontext)
        {
            _mycontext = mycontext;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var employer = await _mycontext.Employers
                .FirstOrDefaultAsync(e => e.AppUserId == userId);

            if (employer == null)
            {
                TempData["Error"] = "İşveren profili bulunamadı. Lütfen sistem yöneticisiyle iletişime geçin.";
                return View(new List<Job>());
            }

            var jobs = await _mycontext.Jobs
                .Where(j => j.EmployerId == employer.Id && !j.IsDeleted)
                .OrderByDescending(j => j.CreateDate)
                .ToListAsync();

            return View(jobs);
        }

        [HttpGet]
        public async Task<IActionResult> CreateJob()
        {
            var skills = await _mycontext.Skills.OrderBy(s => s.Name).ToListAsync();
            ViewBag.Skills = skills;
            return View(new CreateJobDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob(CreateJobDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var employer = await _mycontext.Employers
                .FirstOrDefaultAsync(e => e.AppUserId == userId);

            if (employer == null)
            {
                TempData["Error"] = "İşveren profili bulunamadı.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Department))
            {
                TempData["Error"] = "Pozisyon başlığı ve departman zorunludur.";
                ViewBag.Skills = await _mycontext.Skills.OrderBy(s => s.Name).ToListAsync();
                return View(dto);
            }

            var newJob = new Job
            {
                Title = dto.Title.Trim(),
                Department = dto.Department.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                EmployerId = employer.Id,
                
            };
            await _mycontext.SaveChangesAsync();
            if (dto.SelectedSkillIds != null && dto.SelectedSkillIds.Any())
            {
                newJob.JobSkills = dto.SelectedSkillIds
                    .Select(skillId => new JobSkill
                    {
                        SkillId = skillId,
                        EmployerId = employer.Id,
                        JobId = newJob.Id
                    })
                    .ToList();
            }

            _mycontext.Jobs.Add(newJob);
            await _mycontext.SaveChangesAsync();

            TempData["Success"] = $"\"{dto.Title}\" ilanı başarıyla yayınlandı.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var employer = await _mycontext.Employers
                .FirstOrDefaultAsync(e => e.AppUserId == userId);

            if (employer != null)
            {
                var job = await _mycontext.Jobs
                    .FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == employer.Id);

                if (job != null)
                {
                    job.SoftDelete();
                    await _mycontext.SaveChangesAsync();
                    TempData["Success"] = "İlan silindi.";
                }
            }

            return RedirectToAction("Index");
        }
    }
}
