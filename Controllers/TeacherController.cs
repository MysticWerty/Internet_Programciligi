using System.Security.Claims;
using Internet_Programciligi.Models;
using Internet_Programciligi.Repositories;
using Internet_Programciligi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Programciligi.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly ClassroomRepository _classroomRepo;
        private readonly HomeworkRepository _homeworkRepo;
        private readonly UserRepository _userRepo;

        public TeacherController(
            ClassroomRepository classroomRepo,
            HomeworkRepository homeworkRepo,
            UserRepository userRepo)
        {
            _classroomRepo = classroomRepo;
            _homeworkRepo = homeworkRepo;
            _userRepo = userRepo;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        public IActionResult Index()
        {
            var classes = _classroomRepo.GetByTeacherId(GetCurrentUserId());
            return View(classes);
        }

        [HttpGet]
        public IActionResult AddClass()
        {
            return View(new Classroom());
        }

        [HttpPost]
        public IActionResult AddClass(Classroom model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.TeacherId = GetCurrentUserId();
            _classroomRepo.Add(model);
            return RedirectToAction("Index");
        }

        public IActionResult DeleteClass(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom != null && classroom.TeacherId == GetCurrentUserId())
            {
                _classroomRepo.Delete(id);
            }
            return RedirectToAction("Index");
        }

        public IActionResult ClassDetails(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                return RedirectToAction("Index");
            }

            ViewBag.Students = _classroomRepo.GetStudentsInClass(id);
            ViewBag.AllStudents = _userRepo.GetStudents();
            ViewBag.Homeworks = _homeworkRepo.GetByClassroomId(id);
            return View(classroom);
        }

        [HttpPost]
        public IActionResult AddStudent(int classroomId, int studentId)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            if (classroom != null && classroom.TeacherId == GetCurrentUserId())
            {
                _classroomRepo.AddStudent(classroomId, studentId);
            }
            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        public IActionResult RemoveStudent(int classroomId, int studentId)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            if (classroom != null && classroom.TeacherId == GetCurrentUserId())
            {
                _classroomRepo.RemoveStudent(classroomId, studentId);
            }
            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        [HttpGet]
        public IActionResult AddHomework()
        {
            ViewBag.Classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
            var model = new HomeworkViewModel
            {
                DueDate = DateTime.Today.AddDays(7)
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult AddHomework(HomeworkViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
                return View(model);
            }

            var classroom = _classroomRepo.GetById(model.ClassroomId);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                return RedirectToAction("Index");
            }

            var hw = new Homework
            {
                Title = model.Title,
                Description = model.Description,
                DueDate = model.DueDate,
                ClassroomId = model.ClassroomId,
                StudentId = model.StudentId
            };

            _homeworkRepo.Add(hw);
            return RedirectToAction("ClassDetails", new { id = model.ClassroomId });
        }

        public IActionResult DeleteHomework(int id, int classroomId)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            if (classroom != null && classroom.TeacherId == GetCurrentUserId())
            {
                _homeworkRepo.Delete(id);
            }
            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        [HttpGet]
        public IActionResult GetStudentsByClass(int classroomId)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            var result = new List<object>();

            if (classroom != null && classroom.TeacherId == GetCurrentUserId())
            {
                var students = _classroomRepo.GetStudentsInClass(classroomId);
                foreach (var s in students)
                {
                    result.Add(new { id = s.Id, fullName = s.FullName });
                }
            }

            return Json(result);
        }
    }
}
