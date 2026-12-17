using System.Security.Claims;
using AutoMapper;
using Internet_Programciligi.Hubs;
using Internet_Programciligi.Models;
using Internet_Programciligi.Repositories;
using Internet_Programciligi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Internet_Programciligi.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly ClassroomRepository _classroomRepo;
        private readonly HomeworkRepository _homeworkRepo;
        private readonly UserRepository _userRepo;
        private readonly SubmissionRepository _submissionRepo;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<AdminHub> _hub;
        private readonly IMapper _mapper;

        public TeacherController(
            ClassroomRepository classroomRepo,
            HomeworkRepository homeworkRepo,
            UserRepository userRepo,
            SubmissionRepository submissionRepo,
            IWebHostEnvironment env,
            IHubContext<AdminHub> hub,
            IMapper mapper)
        {
            _classroomRepo = classroomRepo;
            _homeworkRepo = homeworkRepo;
            _userRepo = userRepo;
            _submissionRepo = submissionRepo;
            _env = env;
            _hub = hub;
            _mapper = mapper;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        public IActionResult Index()
        {
            var classes = _classroomRepo.GetByTeacherId(GetCurrentUserId());
            var studentCounts = new Dictionary<int, int>();
            var homeworkCounts = new Dictionary<int, int>();

            foreach (var c in classes)
            {
                studentCounts[c.Id] = _classroomRepo.GetStudentsInClass(c.Id).Count;
                homeworkCounts[c.Id] = _homeworkRepo.GetByClassroomId(c.Id).Count;
            }

            ViewBag.StudentCounts = studentCounts;
            ViewBag.HomeworkCounts = homeworkCounts;
            return View(classes);
        }

        [HttpGet]
        public IActionResult AddClass()
        {
            return View(new Classroom());
        }

        [HttpPost]
        public async Task<IActionResult> AddClass(Classroom model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.TeacherId = GetCurrentUserId();
            _classroomRepo.Add(model);
            await _hub.Clients.All.SendAsync("ReceiveNotification", "Yeni sınıf oluşturuldu: " + model.Name, DateTime.Now.ToString("HH:mm:ss"));
            await _hub.Clients.All.SendAsync("UpdateStats", "classroom", "");
            TempData["Success"] = "Sınıf oluşturuldu.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult EditClass(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Index");
            }
            return View(classroom);
        }

        [HttpPost]
        public IActionResult EditClass(Classroom model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = _classroomRepo.GetById(model.Id);
            if (existing == null || existing.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Index");
            }

            existing.Name = model.Name;
            _classroomRepo.Update(existing);
            TempData["Success"] = "Sınıf güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteClass(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Index");
            }

            _classroomRepo.Delete(id);
            TempData["Success"] = "Sınıf silindi.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ClassDetails(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Index");
            }

            var students = _classroomRepo.GetStudentsInClass(id);
            var allStudents = await _userRepo.GetUsersByRoleAsync("Student");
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
        public IActionResult AddStudent(int classroomId, List<int> studentIds)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Index");
            }

            if (studentIds == null || studentIds.Count == 0)
            {
                TempData["Error"] = "Lütfen en az bir öğrenci seçiniz.";
                return RedirectToAction("ClassDetails", new { id = classroomId });
            }

            foreach (var sid in studentIds)
            {
                _classroomRepo.AddStudent(classroomId, sid);
            }

            TempData["Success"] = "Seçilen öğrenciler sınıfa eklendi.";
            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveStudent(int classroomId, int studentId)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Index");
            }

            _classroomRepo.RemoveStudent(classroomId, studentId);
            TempData["Success"] = "Öğrenci sınıftan çıkarıldı.";
            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        [HttpGet]
        public IActionResult AddHomework(int? classroomId)
        {
            var classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
            ViewBag.Classrooms = classrooms;

            var model = new HomeworkViewModel
            {
                DueDate = DateTime.Today.AddDays(7).AddHours(23).AddMinutes(59)
            };

            if (classroomId.HasValue)
            {
                foreach (var c in classrooms)
                {
                    if (c.Id == classroomId.Value)
                    {
                        model.ClassroomId = classroomId.Value;
                        break;
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        [RequestSizeLimit(524288000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
        public async Task<IActionResult> AddHomework(HomeworkViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
                return View(model);
            }

            var classroom = _classroomRepo.GetById(model.ClassroomId);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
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

            var hw = _mapper.Map<Homework>(model);
            hw.FileName = fileName;
            hw.FilePath = filePath;

            _homeworkRepo.Add(hw);
            await _hub.Clients.All.SendAsync("ReceiveNotification", "Yeni ödev verildi: " + hw.Title + " (" + classroom.Name + ")", DateTime.Now.ToString("HH:mm:ss"));
            await _hub.Clients.All.SendAsync("UpdateStats", "homework", "");
            TempData["Success"] = "Ödev başarıyla oluşturuldu.";
            return RedirectToAction("ClassDetails", new { id = model.ClassroomId });
        }

        [HttpGet]
        public IActionResult EditHomework(int id)
        {
            var hw = _homeworkRepo.GetById(id);
            if (hw == null || hw.Classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("Index");
            }

            ViewBag.Classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
            ViewBag.HomeworkId = hw.Id;
            ViewBag.ExistingFileName = hw.FileName;
            ViewBag.ExistingFilePath = hw.FilePath;

            var model = _mapper.Map<HomeworkViewModel>(hw);

            return View(model);
        }

        [HttpPost]
        [RequestSizeLimit(524288000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
        public IActionResult EditHomework(int id, HomeworkViewModel model, bool removeFile)
        {
            var existing = _homeworkRepo.GetById(id);
            if (existing == null || existing.Classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
                ViewBag.HomeworkId = id;
                ViewBag.ExistingFileName = existing.FileName;
                ViewBag.ExistingFilePath = existing.FilePath;
                return View(model);
            }

            var targetClass = _classroomRepo.GetById(model.ClassroomId);
            if (targetClass == null || targetClass.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Seçilen sınıf size ait değil.";
                return RedirectToAction("Index");
            }

            if (model.File != null && model.File.Length > 0)
            {
                if (model.File.Length > 500L * 1024 * 1024)
                {
                    ModelState.AddModelError("File", "Dosya boyutu en fazla 500 MB olabilir.");
                    ViewBag.Classrooms = _classroomRepo.GetByTeacherId(GetCurrentUserId());
                    ViewBag.HomeworkId = id;
                    ViewBag.ExistingFileName = existing.FileName;
                    ViewBag.ExistingFilePath = existing.FilePath;
                    return View(model);
                }

                if (!string.IsNullOrEmpty(existing.FilePath))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, existing.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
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

                existing.FileName = safeName;
                existing.FilePath = "/uploads/" + uniqueName;
            }
            else if (removeFile)
            {
                if (!string.IsNullOrEmpty(existing.FilePath))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, existing.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
                existing.FileName = null;
                existing.FilePath = null;
            }

            _mapper.Map(model, existing);

            _homeworkRepo.Update(existing);
            TempData["Success"] = "Ödev güncellendi.";
            return RedirectToAction("ClassDetails", new { id = model.ClassroomId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteHomework(int id, int classroomId)
        {
            var classroom = _classroomRepo.GetById(classroomId);
            if (classroom == null || classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Index");
            }

            var hw = _homeworkRepo.GetById(id);
            if (hw == null || hw.ClassroomId != classroomId)
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("ClassDetails", new { id = classroomId });
            }

            _homeworkRepo.Delete(id);
            TempData["Success"] = "Ödev silindi.";
            return RedirectToAction("ClassDetails", new { id = classroomId });
        }

        public IActionResult HomeworkSubmissions(int id)
        {
            var hw = _homeworkRepo.GetById(id);
            if (hw == null || hw.Classroom.TeacherId != GetCurrentUserId())
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("Index");
            }

            var submissions = _submissionRepo.GetByHomeworkId(id);
            var classStudents = _classroomRepo.GetStudentsInClass(hw.ClassroomId);
            var targetStudents = new List<User>();

            foreach (var s in classStudents)
            {
                if (!hw.StudentId.HasValue || hw.StudentId.Value == s.Id)
                {
                    targetStudents.Add(s);
                }
            }

            var notSubmitted = new List<User>();
            foreach (var s in targetStudents)
            {
                bool found = false;
                foreach (var sub in submissions)
                {
                    if (sub.StudentId == s.Id)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    notSubmitted.Add(s);
                }
            }

            ViewBag.Homework = hw;
            ViewBag.TargetCount = targetStudents.Count;
            ViewBag.NotSubmittedStudents = notSubmitted;
            return View(submissions);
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
