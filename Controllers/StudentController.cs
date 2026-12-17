using System.Security.Claims;
using Internet_Programciligi.Hubs;
using Internet_Programciligi.Models;
using Internet_Programciligi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Internet_Programciligi.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ClassroomRepository _classroomRepo;
        private readonly HomeworkRepository _homeworkRepo;
        private readonly SubmissionRepository _submissionRepo;
        private readonly UserRepository _userRepo;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<AdminHub> _hub;

        public StudentController(
            ClassroomRepository classroomRepo,
            HomeworkRepository homeworkRepo,
            SubmissionRepository submissionRepo,
            UserRepository userRepo,
            IWebHostEnvironment env,
            IHubContext<AdminHub> hub)
        {
            _classroomRepo = classroomRepo;
            _homeworkRepo = homeworkRepo;
            _submissionRepo = submissionRepo;
            _userRepo = userRepo;
            _env = env;
            _hub = hub;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        private bool StudentCanAccessHomework(int studentId, Homework hw)
        {
            if (hw == null)
            {
                return false;
            }

            var classes = _classroomRepo.GetClassesByStudentId(studentId);
            bool isEnrolled = false;
            foreach (var c in classes)
            {
                if (c.Id == hw.ClassroomId)
                {
                    isEnrolled = true;
                    break;
                }
            }

            if (!isEnrolled)
            {
                return false;
            }

            if (hw.StudentId != null && hw.StudentId != studentId)
            {
                return false;
            }

            return true;
        }

        public IActionResult Index(int? classroomId, string status)
        {
            int studentId = GetCurrentUserId();
            var classes = _classroomRepo.GetClassesByStudentId(studentId);

            var classIds = new List<int>();
            int? selectedId = null;

            if (classroomId.HasValue)
            {
                foreach (var c in classes)
                {
                    if (c.Id == classroomId.Value)
                    {
                        classIds.Add(c.Id);
                        selectedId = c.Id;
                        break;
                    }
                }
            }

            if (!selectedId.HasValue)
            {
                foreach (var c in classes)
                {
                    classIds.Add(c.Id);
                }
            }

            var allHomeworks = _homeworkRepo.GetForStudent(studentId, classIds);
            var mySubmissions = _submissionRepo.GetByStudentId(studentId);
            var submittedIds = new List<int>();
            foreach (var sub in mySubmissions)
            {
                submittedIds.Add(sub.HomeworkId);
            }

            var filteredHomeworks = new List<Homework>();
            foreach (var hw in allHomeworks)
            {
                bool isSubmitted = submittedIds.Contains(hw.Id);
                if (status == "submitted" && !isSubmitted)
                {
                    continue;
                }
                if (status == "pending" && isSubmitted)
                {
                    continue;
                }
                filteredHomeworks.Add(hw);
            }

            ViewBag.Classrooms = classes;
            ViewBag.SelectedClassroomId = selectedId;
            ViewBag.SubmittedIds = submittedIds;
            ViewBag.Status = status;
            return View(filteredHomeworks);
        }

        public IActionResult HomeworkDetails(int id, int? classroomId)
        {
            int studentId = GetCurrentUserId();
            var hw = _homeworkRepo.GetById(id);

            if (!StudentCanAccessHomework(studentId, hw))
            {
                TempData["Error"] = "Ödev bulunamadı veya erişim izniniz yok.";
                return RedirectToAction("Index");
            }

            ViewBag.Submission = _submissionRepo.GetByHomeworkAndStudent(id, studentId);
            ViewBag.ClassroomId = classroomId;
            ViewBag.SavedNote = TempData["SavedNote"] as string;
            return View(hw);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(524288000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
        public async Task<IActionResult> SubmitHomework(int homeworkId, string note, IFormFile file, int? classroomId)
        {
            int studentId = GetCurrentUserId();
            var hw = _homeworkRepo.GetById(homeworkId);

            if (!StudentCanAccessHomework(studentId, hw))
            {
                TempData["Error"] = "Ödev bulunamadı veya erişim izniniz yok.";
                return RedirectToAction("Index");
            }

            if (DateTime.Now > hw.DueDate)
            {
                TempData["SavedNote"] = note;
                TempData["Error"] = "Teslim süresi doldu.";
                return RedirectToAction("HomeworkDetails", new { id = homeworkId, classroomId = classroomId });
            }

            var existing = _submissionRepo.GetByHomeworkAndStudent(homeworkId, studentId);

            if ((file == null || file.Length == 0) && existing == null && string.IsNullOrWhiteSpace(note))
            {
                TempData["SavedNote"] = note;
                TempData["Error"] = "Lütfen bir dosya veya not ekleyiniz.";
                return RedirectToAction("HomeworkDetails", new { id = homeworkId, classroomId = classroomId });
            }

            string fileName = existing != null ? existing.FileName : null;
            string filePath = existing != null ? existing.FilePath : null;

            if (file != null && file.Length > 0)
            {
                if (file.Length > 500L * 1024 * 1024)
                {
                    TempData["SavedNote"] = note;
                    TempData["Error"] = "Dosya boyutu en fazla 500 MB olabilir.";
                    return RedirectToAction("HomeworkDetails", new { id = homeworkId, classroomId = classroomId });
                }

                if (existing != null && !string.IsNullOrEmpty(existing.FilePath))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, existing.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string submissionsFolder = Path.Combine(_env.WebRootPath, "submissions");
                if (!Directory.Exists(submissionsFolder))
                {
                    Directory.CreateDirectory(submissionsFolder);
                }

                string safeName = Path.GetFileName(file.FileName);
                string uniqueName = Guid.NewGuid().ToString() + "_" + safeName;
                string fullPath = Path.Combine(submissionsFolder, uniqueName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                fileName = safeName;
                filePath = "/submissions/" + uniqueName;
            }

            if (existing == null)
            {
                existing = new HomeworkSubmission
                {
                    HomeworkId = homeworkId,
                    StudentId = studentId
                };
            }

            existing.Note = note;
            existing.FileName = fileName;
            existing.FilePath = filePath;
            existing.SubmittedAt = DateTime.Now;

            _submissionRepo.SaveOrUpdate(existing);
            var student = _userRepo.GetById(studentId);
            string studentName = student != null ? student.FullName : User.Identity.Name;
            await _hub.Clients.All.SendAsync("ReceiveNotification", "Ödev teslim edildi: " + studentName + " → " + hw.Title, DateTime.Now.ToString("HH:mm:ss"));
            TempData["Success"] = "Ödeviniz teslim edildi.";
            return RedirectToAction("HomeworkDetails", new { id = homeworkId, classroomId = classroomId });
        }
    }
}
