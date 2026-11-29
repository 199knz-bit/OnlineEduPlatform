using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineEduPlatform.Authorization;
using OnlineEduPlatform.Data;
using SQLitePCL;

namespace OnlineEduPlatform.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppDbContext _context;
        private readonly ILogger<CoursesController> _logger;
        public AdminController(AppDbContext context, UserManager<IdentityUser> userManager, ILogger<CoursesController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> ToggleActive(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // Не позволявай на admin да деактивира себе си
            if (user.Id == _userManager.GetUserId(User))
                return BadRequest("Не можеш да деактивираш собствения си акаунт.");

            user.LockoutEnd = user.LockoutEnd > DateTimeOffset.UtcNow
                ? null
                : DateTimeOffset.MaxValue;

            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            if (user.Id == _userManager.GetUserId(User))
                return BadRequest("Не можеш да изтриеш собствения си акаунт.");

            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == user.Id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
            }

            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);
            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            _logger.LogInformation("Admin {Admin} permanently deleted user {Email}",
                User.Identity?.Name, user.Email);

            return RedirectToAction(nameof(Users));
        }
    }
}
