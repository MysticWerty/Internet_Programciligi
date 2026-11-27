using System.Security.Claims;
using Internet_Programciligi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Programciligi.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ClassroomRepository _classroomRepo;
        private readonly HomeworkRepository _homeworkRepo;

        public StudentController(ClassroomRepository classroomRepo, HomeworkRepository homeworkRepo)
        {
            _classroomRepo = classroomRepo;
            _homeworkRepo = homeworkRepo;
        }

        public IActionResult Index()
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var classes = _classroomRepo.GetClassesByStudentId(studentId);

            var classIds = new List<int>();
            foreach (var c in classes)
            {
                classIds.Add(c.Id);
            }

            var homeworks = _homeworkRepo.GetForStudent(studentId, classIds);
            ViewBag.Classrooms = classes;
            return View(homeworks);
        }
    }
}
