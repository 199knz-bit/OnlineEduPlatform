using Microsoft.AspNetCore.Identity;
using OnlineEduPlatform.Models;
using System.Runtime.CompilerServices;
using OnlineEduPlatform.Authorization;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Runtime.InteropServices;

namespace OnlineEduPlatform.Data
{
    public class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db, UserManager<IdentityUser> userManager)
        {
            SeedDomainData(db);
            await SeedIdentityUserAsync(db, userManager);
        }
        public static void SeedDomainData(AppDbContext db)
        {
            if (db.Teachers.Any())
                return;

            var teacher1 = new Teacher { Name = "Иван Петров", Email = "pivan@example.com" };
            var teacher2 = new Teacher { Name = "Мария Иванова", Email = "imaria@example.com" };
            var teacher3 = new Teacher { Name = "Александър Соколов", Email = "saleksandar@example.com" };
            db.Teachers.AddRange(teacher1, teacher2, teacher3);
            db.SaveChanges();

            var course1 = new Course { Name = "Основи на C#", TeacherId = teacher1.Id };
            var course2 = new Course { Name = "Софтуерни технологии", TeacherId = teacher2.Id };
            db.Courses.AddRange(course1, course2);
            db.SaveChanges();

            var student1 = new Student { Name = "Георги Димитров", Email = "dgeorgi@example.com" };
            var student2 = new Student { Name = "Елена Колева", Email = "kelena@example.com" };
            var student3 = new Student { Name = "Димитър Петров", Email = "pmitko@example.com" };
            var student4 = new Student { Name = "Петър Петков", Email = "ppetar@example.com" };
            var student5 = new Student { Name = "Боян Василев", Email = "vboian@example.com" };
            db.Students.AddRange(student1, student2, student3, student4, student5);
            db.SaveChanges();

            course1.Students.Add(student1);
            course1.Students.Add(student2);
            course2.Students.Add(student4);
            course2.Students.Add(student3);
            course2.Students.Add(student5);
            db.SaveChanges();
        }

        private static async Task SeedIdentityUserAsync(AppDbContext db, UserManager<IdentityUser> userManager)
        {
            foreach (var teacher in db.Teachers.Where(t => t.UserId == null).ToList())
            {
                await CreateUserForPersonAsync(
                    db, userManager, teacher.Email, Roles.Teacher, "Teacher123!",
                    userId => teacher.UserId = userId);
            }
            foreach (var student in db.Students.Where(s => s.UserId == null).ToList())
            {
                await CreateUserForPersonAsync(
                    db, userManager, student.Email, Roles.Student, "Student123!",
                    userId => student.UserId = userId);
            }
        }

        private static async Task CreateUserForPersonAsync(
            AppDbContext db,
            UserManager<IdentityUser> userManager,
            string email,
            string role,
            string password,
            Action<string> assignUserId)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
            {
                assignUserId(existing.Id);
                await db.SaveChangesAsync();
                return;
            }

            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new Exception($"FAILED TO CREATE USER {email}: " + string.Join(", ", result.Errors.Select(e=> e.Description)));
            }

            await userManager.AddToRoleAsync(user, role);

            assignUserId(user.Id);
            await db.SaveChangesAsync();
        }
    }
}
