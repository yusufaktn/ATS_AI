using ATS_AI.Context;
using ATS_AI.Models;
using ATS_AI.Models.Enum;
using Microsoft.AspNetCore.Identity;

public static class DbSeeder
{
    public static async Task SeedDefaultUserAsync(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole<int>> roleManager,
        MyContext context)
    {
       
        if (!await roleManager.RoleExistsAsync("Employer"))
        {
            await roleManager.CreateAsync(new IdentityRole<int> { Name = "Employer" });
        }

        if (!await roleManager.RoleExistsAsync("Candidate"))
        {
            await roleManager.CreateAsync(new IdentityRole<int> { Name = "Candidate" });
        }

        // 1.Şirket
        var defaultUser = await userManager.FindByEmailAsync("aktn@yazilim.com");

        if (defaultUser == null)
        {
            var user = new AppUser
            {
                FirstName = "Aktan",
                LastName = "Yazılım",
                UserName = "aktn@yazilim.com",
                Email = "aktn@yazilim.com",
                EmailConfirmed = true,
                UserType = UserType.Employer
            };

            var result = await userManager.CreateAsync(user, "Aktn123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Employer");
                context.Employers.Add(new Employer
                {
                    AppUserId = user.Id,
                    CompanyName = "AKTN Yazılım",
                    WebSite = "https://aktnyzlm.com",
                    Industry = "Yazılım"
                });
                await context.SaveChangesAsync();
            }
        }
        else
        {
            // Kullanıcı var ama Employer kaydı yoksa oluştur
            var hasEmployer = context.Employers.Any(e => e.AppUserId == defaultUser.Id);
            if (!hasEmployer)
            {
                context.Employers.Add(new Employer
                {
                    AppUserId = defaultUser.Id,
                    CompanyName = "AKTN Yazılım",
                    WebSite = "https://aktnyzlm.com",
                    Industry = "Yazılım"
                });
                await context.SaveChangesAsync();
            }
        }

        //2. Şirket
        var defaultUser1 = await userManager.FindByEmailAsync("techyazilim@hotmail.com");

        if (defaultUser == null)
        {
            var user = new AppUser
            {
                FirstName = "Tech",
                LastName = "Yazılım",
                UserName = "techyazilim@hotmail.com",
                Email = "techyazilim@hotmail.com",
                EmailConfirmed = true,
                UserType = UserType.Employer
            };

            var result = await userManager.CreateAsync(user, "Tech123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Employer");
                context.Employers.Add(new Employer
                {
                    AppUserId = user.Id,
                    CompanyName = "Tech Yazılım",
                    WebSite = "https://techyazilim.com",
                    Industry = "Yazılım"
                });
                await context.SaveChangesAsync();
            }
        }
        else
        {
            // Kullanıcı var ama Employer kaydı yoksa oluştur
            var hasEmployer = context.Employers.Any(e => e.AppUserId == defaultUser.Id);
            if (!hasEmployer)
            {
                context.Employers.Add(new Employer
                {
                    AppUserId = defaultUser.Id,
                    CompanyName = "Tech Yazılım",
                    WebSite = "https://techyazilim.com",
                    Industry = "Yazılım"
                });
                await context.SaveChangesAsync();
            }
        }

        // 1. aday kullanıcısı
        var candidateUser = await userManager.FindByEmailAsync("yusufaktan@gmail.com");
        if (candidateUser == null)
        {
            var newCandidate = new AppUser
            {
                FirstName = "Yusuf",
                LastName = "Aktan",
                UserName = "yusufaktan@gmail.com",
                Email = "yusufaktan@gmail.com",
                EmailConfirmed = true,
                UserType = UserType.Candidate
            };
            var candidateResult = await userManager.CreateAsync(newCandidate, "Yusuf123!");
            if (candidateResult.Succeeded)
            {
                await userManager.AddToRoleAsync(newCandidate, "Candidate");
                var candidateProfile = new Candidate
                {
                    AppUserId = newCandidate.Id,
                    FullName = "Yusuf Aktan",
                    Cv_Path = string.Empty,
                    Resume_Text = string.Empty
                };
                context.Candidates.Add(candidateProfile);
                await context.SaveChangesAsync();
            }
        }

        // 2. aday kullanıcısı
        var candidateUser1 = await userManager.FindByEmailAsync("deneme@gmail.com");
        if (candidateUser == null)
        {
            var newCandidate = new AppUser
            {
                FirstName = "Deneme",
                LastName = "Test",
                UserName = "deneme@gmail.com",
                Email = "deneme@gmail.com",
                EmailConfirmed = true,
                UserType = UserType.Candidate
            };
            var candidateResult = await userManager.CreateAsync(newCandidate, "Deneme123!");
            if (candidateResult.Succeeded)
            {
                await userManager.AddToRoleAsync(newCandidate, "Candidate");
                var candidateProfile = new Candidate
                {
                    AppUserId = newCandidate.Id,
                    FullName = "Deneme Test",
                    Cv_Path = string.Empty,
                    Resume_Text = string.Empty
                };
                context.Candidates.Add(candidateProfile);
                await context.SaveChangesAsync();
            }
        }
    }
}