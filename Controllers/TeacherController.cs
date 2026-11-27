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
        private readonly IWebHostEnvironment _env;

        public TeacherController(
            ClassroomRepository classroomRepo,
            HomeworkRepository homeworkRepo,
            UserRepository userRepo,
            IWebHostEnvironment env)
        {
            _classroomRepo = classroomRepo;
            _homeworkRepo = homeworkRepo;
            _userRepo = userRepo;
            _env = env;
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

            var students = _classroomRepo.GetStudentsInClass(id);
            var allStudents = _userRepo.GetStudents();
            var availableStudents = new List<User>();

            foreach (var s in allStudents)
            {
                bool alreadyInClass = false;
                foreach (var enrolled in students)
                {
                    if (enrolled.Id == s.Id)
                    {
                        alreadyInClass = true;
                        break;
                    }
                }
                if (!alreadyInClass)
                {
                    availableStudents.Add(s);
                }
            }

            ViewBag.Students = students;
            ViewBag.AvailableStudents = availableStudents;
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
                DueDate = DateTime.Today.AddDays(7).AddHours(23).AddMinutes(59)
            };
            return View(model);
        }

        [HttpPost]
        [RequestSizeLimit(524288000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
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

            string fileName = null;
            string filePath = null;

            if (model.File != null && model.File.Length > 0)
            {
                if (model.File.Length > 500L * 1024 * 1024)
                {
                    ModelState.AddModelError("File", "Dosya boyutu en fazla 500 MB olabilir.");
                    ViewBag.Classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
                    return View(model);
                }

                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string safeName = Path.GetFileName(model.File.FileName);
                string uniqueName = Guid.NewGuid().ToString() + "_" + safeName;
                string fullPath = Path.Combine(uploadsFolder, uniqueName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    model.File.CopyTo(stream);
                }

                fileName = safeName;
                filePath = "/uploads/" + uniqueName;
            }

            var hw = new Homework
            {
                Title = model.Title,
                Description = model.Description,
                DueDate = model.DueDate,
                ClassroomId = model.ClassroomId,
                StudentId = model.StudentId,
                FileName = fileName,
                FilePath = filePath
            };

            _homeworkRepo.Add(hw);
            return RedirectToAction("ClassDetails", new { id = model.ClassroomId });
        }

        public IActionResult DeleteHomework(int id, int classroomId)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            if (classroom != null && classroom.TeacherId == GetCurrentUserId())
            {
                var hw = _homeworkRepo.GetById(id);
                if (hw != null && hw.ClassroomId == classroomId)
                {
                    if (!string.IsNullOrEmpty(hw.FilePath))
                    {
                        string relativePath = hw.FilePath.TrimStart('/');
                        string physicalPath = Path.Combine(_env.WebRootPath, relativePath);
                        if (System.IO.File.Exists(physicalPath))
                        {
                            System.IO.File.Delete(physicalPath);
                        }
                    }
                    _homeworkRepo.Delete(id);
                }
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
