using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineEduPlatform.Authorization;
using OnlineEduPlatform.Data;
using OnlineEduPlatform.Models;
using OnlineEduPlatform.Models.ViewModels;
using System.Security.Claims;

namespace OnlineEduPlatform.Controllers;

public class CoursesController : Controller
{
    private readonly AppDbContext _context;
    private readonly ILogger<CoursesController> _logger;
    public CoursesController(AppDbContext context, ILogger<CoursesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET Courses
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses
            .Include(c => c.Teacher)
            .Include(c => c.Students)
            .ToListAsync();
        return View(courses);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Teacher}")]
    public IActionResult Create()
    {
        var model = new CreateCourseViewModel();
        if (User.IsInRole(Roles.Admin))
        {
            model.AvailableTeachers = _context.Teachers.ToList();
        }

        return View(model);
    }


    // POST Courses/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Teacher}")]
    public async Task<IActionResult> Create(CreateCourseViewModel model)
    {
        if (User.IsInRole(Roles.Teacher))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == identityUserId);
            if (teacher == null) return Forbid();

            var course = new Course
            {
                Name = model.Name,
                TeacherId = teacher.Id
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        if (User.IsInRole(Roles.Admin))
        {
            if (model.SelectedTeacherId == null)
            {
                ModelState.AddModelError(nameof(model.SelectedTeacherId), "Трябва да изберете учител.");
                model.AvailableTeachers = _context.Teachers.ToList();
                return View(model);
            }

            var course = new Course
            {
                Name = model.Name,
                TeacherId = model.SelectedTeacherId.Value
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        model.AvailableTeachers = _context.Teachers.ToList();
        return View(model);
    }

    // GET Courses/Enroll
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Enroll(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (course == null) return NotFound();

        var teacher = await GetCurrentTeacherAsync();
        if (teacher == null || course.TeacherId != teacher.Id) return Forbid();

        var enrolledStudents = course.Students.Select(s => s.Id).ToList();

        ViewBag.Students = _context.Students
            .Where(s => !enrolledStudents.Contains(s.Id))
            .ToList();
        ViewBag.Course = course;
        return View();
    }

    // POST Courses/Enroll
    [Authorize(Roles = Roles.Teacher)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int id, int studentId)
    {
        var course = await _context.Courses
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);

        var teacher = await GetCurrentTeacherAsync();
        if (teacher == null || course.TeacherId != teacher.Id)
        {
            return Forbid();
        }

        var student = await _context.Students.FindAsync(studentId);

        if (course == null || student == null) return NotFound();

        if (!course.Students.Any(s => s.Id == studentId))
        {
            course.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id = id });
    }
    // POST Courses/EnrollYourself
    [Authorize(Roles = Roles.Student)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnrollYourself(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);

        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.UserId == identityUserId);

        if (course == null) return NotFound();
        if (student == null) return Forbid();

        if (course.Students.Any(s => s.Id == student.Id))
        {

            return RedirectToAction(nameof(Details), new { id });
        }

        course.Students.Add(student);
        await _context.SaveChangesAsync();


        return RedirectToAction(nameof(Index), new { id });
    }

    [Authorize(Roles = Roles.Student)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LeaveCourse(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);

        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.UserId == identityUserId);

        if (course == null) return NotFound();
        if (student == null) return Forbid();

        if (!course.Students.Any(s => s.Id == student.Id))
        {

            return RedirectToAction(nameof(Index), new { id });
        }

        course.Students.Remove(student);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id });
    }

    // GET Courses/Details
    [Authorize]
    public async Task<IActionResult> Details(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Teacher)
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return NotFound();

        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.UserId == identityUserId);
        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.UserId == identityUserId);

        return View(new CourseDetailsViewModel
        {
            Course = course,
            IsEnrolled = student != null && course.Students.Any(s => s.Id == student.Id),
            IsOwner = teacher != null && course.TeacherId == teacher.Id
        });
    }

    //POST Delete
    [Authorize(Roles = $"{Roles.Admin}, {Roles.Teacher}")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return NotFound();

        if (!User.IsInRole(Roles.Admin))
        {
            var teacher = await GetCurrentTeacherAsync();
            if (teacher == null || course.TeacherId != teacher.Id) return Forbid();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<Teacher?> GetCurrentTeacherAsync()
    {
        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _context.Teachers
            .FirstOrDefaultAsync(t => t.UserId == identityUserId);
    }
}
