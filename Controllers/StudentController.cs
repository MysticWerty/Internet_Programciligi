using System.Security.Claims;
using Internet_Programciligi.Models;
using Internet_Programciligi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internet_Programciligi.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController(
        IRepository<ClassroomStudent> csRepo,
        IRepository<Homework> homeworkRepo) : Controller
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public IActionResult Index()
        {
            var classrooms = csRepo.Query()
                .Where(cs => cs.StudentId == CurrentUserId)
                .Include(cs => cs.Classroom)
                    .ThenInclude(c => c.Teacher)
                .Select(cs => cs.Classroom)
                .OrderBy(c => c.Name)
                .ToList();

            var classroomIds = classrooms.Select(c => c.Id).ToList();

            var homeworks = homeworkRepo.Query()
                .Where(h => classroomIds.Contains(h.ClassroomId) && (h.StudentId == null || h.StudentId == CurrentUserId))
                .Include(h => h.Classroom)
                .OrderBy(h => h.DueDate)
                .ToList();

            ViewBag.Classrooms = classrooms;
            return View(homeworks);
        }
    }
}
