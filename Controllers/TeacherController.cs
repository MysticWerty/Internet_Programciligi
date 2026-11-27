using System.Security.Claims;
using Internet_Programciligi.Models;
using Internet_Programciligi.Repositories;
using Internet_Programciligi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internet_Programciligi.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController(
        IRepository<Classroom> classroomRepo,
        IRepository<ClassroomStudent> csRepo,
        IRepository<Homework> homeworkRepo,
        IRepository<User> userRepo) : Controller
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public IActionResult Index()
        {
            var classrooms = classroomRepo.Query()
                .Where(c => c.TeacherId == CurrentUserId)
                .Include(c => c.ClassroomStudents)
                .Include(c => c.Homeworks)
                .OrderBy(c => c.Name)
                .ToList();

            return View(classrooms);
        }

        [HttpPost]
        public IActionResult CreateClassroom(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Sınıf adı boş olamaz.";
                return RedirectToAction("Index");
            }

            classroomRepo.Add(new Classroom
            {
                Name = name.Trim(),
                TeacherId = CurrentUserId
            });
            classroomRepo.Save();

            TempData["Success"] = "Sınıf oluşturuldu.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteClassroom(int id)
        {
            var classroom = classroomRepo.Query()
                .FirstOrDefault(c => c.Id == id && c.TeacherId == CurrentUserId);

            if (classroom == null)
                return NotFound();

            classroomRepo.Delete(classroom);
            classroomRepo.Save();

            TempData["Success"] = "Sınıf silindi.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ClassDetails(int id)
        {
            var classroom = classroomRepo.Query()
                .Include(c => c.ClassroomStudents)
                    .ThenInclude(cs => cs.Student)
                .Include(c => c.Homeworks)
                    .ThenInclude(h => h.Student)
                .FirstOrDefault(c => c.Id == id && c.TeacherId == CurrentUserId);

            if (classroom == null)
                return NotFound();

            var enrolledIds = classroom.ClassroomStudents.Select(cs => cs.StudentId).ToList();
            ViewBag.AvailableStudents = userRepo.Query()
                .Where(u => u.Role == "Student" && !enrolledIds.Contains(u.Id))
                .OrderBy(u => u.FullName)
                .ToList();

            return View(classroom);
        }

        [HttpPost]
        public IActionResult AddStudent(int classroomId, int studentId)
        {
            var owns = classroomRepo.Query().Any(c => c.Id == classroomId && c.TeacherId == CurrentUserId);
            if (!owns)
                return NotFound();

            var isStudent = userRepo.Query().Any(u => u.Id == studentId && u.Role == "Student");
            var alreadyEnrolled = csRepo.Query().Any(cs => cs.ClassroomId == classroomId && cs.StudentId == studentId);

            if (isStudent && !alreadyEnrolled)
            {
                csRepo.Add(new ClassroomStudent
                {
                    ClassroomId = classroomId,
                    StudentId = studentId
                });
                csRepo.Save();
                TempData["Success"] = "Öğrenci sınıfa eklendi.";
            }

            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        [HttpPost]
        public IActionResult RemoveStudent(int classroomId, int studentId)
        {
            var owns = classroomRepo.Query().Any(c => c.Id == classroomId && c.TeacherId == CurrentUserId);
            if (!owns)
                return NotFound();

            var cs = csRepo.Query().FirstOrDefault(x => x.ClassroomId == classroomId && x.StudentId == studentId);
            if (cs != null)
            {
                csRepo.Delete(cs);
                csRepo.Save();
                TempData["Success"] = "Öğrenci sınıftan çıkarıldı.";
            }

            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        [HttpPost]
        public IActionResult DeleteHomework(int id, int classroomId)
        {
            var hw = homeworkRepo.Query()
                .Include(h => h.Classroom)
                .FirstOrDefault(h => h.Id == id && h.Classroom.TeacherId == CurrentUserId);

            if (hw != null)
            {
                homeworkRepo.Delete(hw);
                homeworkRepo.Save();
                TempData["Success"] = "Ödev silindi.";
            }

            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        [HttpGet]
        public IActionResult AssignHomework(int? classroomId)
        {
            var classrooms = classroomRepo.Query()
                .Where(c => c.TeacherId == CurrentUserId)
                .OrderBy(c => c.Name)
                .ToList();

            ViewBag.Classrooms = classrooms;

            var model = new HomeworkCreateViewModel
            {
                DueDate = DateTime.Today.AddDays(7),
                ClassroomId = classroomId.HasValue && classrooms.Any(c => c.Id == classroomId.Value)
                    ? classroomId.Value
                    : classrooms.FirstOrDefault()?.Id ?? 0
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult AssignHomework(HomeworkCreateViewModel model)
        {
            var owns = classroomRepo.Query().Any(c => c.Id == model.ClassroomId && c.TeacherId == CurrentUserId);
            if (!owns)
                ModelState.AddModelError("ClassroomId", "Geçersiz sınıf seçimi.");

            if (model.StudentId.HasValue && owns)
            {
                var enrolled = csRepo.Query().Any(cs => cs.ClassroomId == model.ClassroomId && cs.StudentId == model.StudentId.Value);
                if (!enrolled)
                    ModelState.AddModelError("StudentId", "Seçilen öğrenci bu sınıfta değil.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Classrooms = classroomRepo.Query()
                    .Where(c => c.TeacherId == CurrentUserId)
                    .OrderBy(c => c.Name)
                    .ToList();
                return View(model);
            }

            homeworkRepo.Add(new Homework
            {
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                DueDate = model.DueDate,
                CreatedAt = DateTime.Now,
                ClassroomId = model.ClassroomId,
                StudentId = model.StudentId
            });
            homeworkRepo.Save();

            TempData["Success"] = "Ödev başarıyla atandı.";
            return RedirectToAction("ClassDetails", new { id = model.ClassroomId });
        }

        [HttpGet]
        public IActionResult GetClassStudents(int classroomId)
        {
            var owns = classroomRepo.Query().Any(c => c.Id == classroomId && c.TeacherId == CurrentUserId);
            if (!owns)
                return Forbid();

            var students = csRepo.Query()
                .Where(cs => cs.ClassroomId == classroomId)
                .Select(cs => new { id = cs.StudentId, fullName = cs.Student.FullName })
                .OrderBy(s => s.fullName)
                .ToList();

            return Json(students);
        }
    }
}
