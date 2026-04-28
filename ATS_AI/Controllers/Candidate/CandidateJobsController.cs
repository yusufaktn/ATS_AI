using ATS_AI.Abstract;
using ATS_AI.Context;
using ATS_AI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATS_AI.Controllers.Candidate
{
    [Authorize(Roles = "Candidate")]
    public class CandidateJobsController : Controller
    {
        private readonly MyContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IGeminiService _geminiservice;

        public CandidateJobsController(MyContext context, IWebHostEnvironment webHostEnvironment, IGeminiService geminiservice)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _geminiservice = geminiservice;
        }

        public async Task<IActionResult> Index()
        {
            var jobs = await _context.Jobs
                .Include(j => j.Employer)
                    .ThenInclude(e => e.AppUser)
                .Include(j => j.JobSkills)
                    .ThenInclude(js => js.Skill)
                .Where(j => !j.IsDeleted && j.Status)
                .OrderByDescending(j => j.CreateDate)
                .ToListAsync();

            // Adayın zaten başvurduğu ilan Id'lerini bul
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.AppUserId == userId);

            var appliedJobIds = new HashSet<int>();
            if (candidate != null)
            {
                appliedJobIds = (await _context.Applications
                    .Where(a => a.CandidateId == candidate.Id)
                    .Select(a => a.JobId)
                    .ToListAsync())
                    .ToHashSet();
            }

            ViewBag.AppliedJobIds = appliedJobIds;
            return View(jobs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId,IFormFile cvfile)
        {
            try
            {


                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
                var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.AppUserId == userId);

                if (candidate == null)
                {
                    TempData["Error"] = "Aday profili bulunamadı.";
                    return RedirectToAction("Index");
                }

                var alreadyApplied = await _context.Applications
                    .AnyAsync(a => a.CandidateId == candidate.Id && a.JobId == jobId);

                if (alreadyApplied)
                {
                    TempData["Error"] = "Bu ilana zaten başvurdunuz.";
                    return RedirectToAction("Index");
                }

                if (cvfile == null)
                {
                    TempData["Error"] = "Cv dosyası bulunamadı.";
                    return RedirectToAction("Index");

                }
                var job = await _context.Jobs.Include(x => x.JobSkills).ThenInclude(x => x.Skill).FirstOrDefaultAsync(x => x.Id == jobId);
                if (job == null)
                {
                    return NotFound("İlan bulunamadı.");
                }
                string uploadsfolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "cvs");
                if (!Directory.Exists(uploadsfolder))
                {
                    Directory.CreateDirectory(uploadsfolder);
                }
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + cvfile.FileName;
                string filepath = Path.Combine(uploadsfolder, uniqueFileName);

                using (var filestream = new FileStream(filepath, FileMode.Create))
                {
                    await cvfile.CopyToAsync(filestream);
                }

                var requiredskills = job.JobSkills.Select(x => x.Skill.Name).ToList();

                var analysisResult = await _geminiservice.AnalayzeAI(filepath, job.Description, job.Title, requiredskills);

                var application = new Application
                {
                    CandidateId = candidate.Id,
                    JobId = jobId,
                    AI_Score = analysisResult.AI_Score,
                    AI_Feedback = analysisResult.AI_Feedback,
                };

                _context.Applications.Add(application);
                await _context.SaveChangesAsync();



                TempData["Success"] = "Başvurunuz başarıyla gönderildi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Bir hata oluştu : {ex.Message} ";
                return RedirectToAction("Index");

            }
        }
    }
}
