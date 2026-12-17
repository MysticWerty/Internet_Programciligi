using System.Security.Claims;
using AutoMapper;
using Internet_Programciligi.Models;
using Internet_Programciligi.Repositories;
using Internet_Programciligi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Programciligi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserRepository _userRepo;
        private readonly ClassroomRepository _classroomRepo;
        private readonly HomeworkRepository _homeworkRepo;
        private readonly SubmissionRepository _submissionRepo;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IMapper _mapper;

        public AdminController(
            UserRepository userRepo,
            ClassroomRepository classroomRepo,
            HomeworkRepository homeworkRepo,
            SubmissionRepository submissionRepo,
            IWebHostEnvironment env,
            UserManager<User> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            IMapper mapper)
        {
            _userRepo = userRepo;
            _classroomRepo = classroomRepo;
            _homeworkRepo = homeworkRepo;
            _submissionRepo = submissionRepo;
            _env = env;
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        private string TranslateIdentityErrors(IdentityResult result)
        {
            string message = "";
            foreach (var err in result.Errors)
            {
                if (err.Code == "DuplicateUserName")
                {
                    message = message + "Bu kullanıcı adı zaten kayıtlı. ";
                }
                else if (err.Code == "InvalidUserName")
                {
                    message = message + "Kullanıcı adı geçersiz karakter içeriyor (sadece harf ve rakam kullanınız). ";
                }
                else if (err.Code == "PasswordTooShort")
                {
                    message = message + "Şifre en az 4 karakter olmalıdır. ";
                }
                else
                {
                    message = message + "İşlem sırasında bir hata oluştu. ";
                }
            }
            return message;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userRepo.GetAll();
            var teachers = await _userRepo.GetUsersByRoleAsync("Teacher");
            var students = await _userRepo.GetUsersByRoleAsync("Student");
            var classrooms = _classroomRepo.GetAll();
            var homeworks = _homeworkRepo.GetAll();

            ViewBag.UserCount = users.Count;
            ViewBag.TeacherCount = teachers.Count;
            ViewBag.StudentCount = students.Count;
            ViewBag.ClassroomCount = classrooms.Count;
            ViewBag.HomeworkCount = homeworks.Count;

            var recentHomeworks = new List<Homework>();
            for (int i = homeworks.Count - 1; i >= 0 && recentHomeworks.Count < 5; i--)
            {
                recentHomeworks.Add(homeworks[i]);
            }

            return View(recentHomeworks);
        }

        public async Task<IActionResult> Users(string role, string search)
        {
            var allUsers = _userRepo.GetAll();
            var result = new List<AdminUserViewModel>();
            string query = string.IsNullOrWhiteSpace(search) ? "" : search.Trim().ToLower();

            foreach (var u in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(u);
                if (!string.IsNullOrEmpty(role) && !roles.Contains(role))
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(query))
                {
                    bool matchName = u.FullName != null && u.FullName.ToLower().Contains(query);
                    bool matchUser = u.UserName != null && u.UserName.ToLower().Contains(query);
                    if (!matchName && !matchUser)
                    {
                        continue;
                    }
                }

                var item = _mapper.Map<AdminUserViewModel>(u);
                item.Roles = roles.ToList();
                result.Add(item);
            }

            ViewBag.Roles = _roleManager.Roles.ToList();
            ViewBag.SelectedRole = role;
            ViewBag.Search = search;
            ViewBag.CurrentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return View(result);
        }

        [HttpGet]
        public IActionResult AddUser()
        {
            ViewBag.Roles = _roleManager.Roles.ToList();
            return View(new AdminUserViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(AdminUserViewModel model)
        {
            if (string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("Password", "Şifre giriniz.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _roleManager.Roles.ToList();
                return View(model);
            }

            var user = _mapper.Map<User>(model);

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                ViewBag.Error = TranslateIdentityErrors(result);
                ViewBag.Roles = _roleManager.Roles.ToList();
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.Role))
            {
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            TempData["Success"] = "Kullanıcı oluşturuldu.";
            return RedirectToAction("Users");
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Users");
            }

            var model = _mapper.Map<AdminUserViewModel>(user);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(AdminUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Users");
            }

            _mapper.Map(model, user);

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                ViewBag.Error = TranslateIdentityErrors(updateResult);
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (!passResult.Succeeded)
                {
                    ViewBag.Error = TranslateIdentityErrors(passResult);
                    return View(model);
                }
            }

            TempData["Success"] = "Kullanıcı güncellendi.";
            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (id == currentUserId)
            {
                TempData["Error"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction("Users");
            }

            await _userRepo.DeleteAsync(id);
            TempData["Success"] = "Kullanıcı silindi.";
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> Roles()
        {
            var roles = _roleManager.Roles.ToList();
            var counts = new Dictionary<string, int>();

            foreach (var r in roles)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(r.Name);
                counts[r.Name] = usersInRole.Count;
            }

            ViewBag.RoleCounts = counts;
            return View(roles);
        }

        [HttpPost]
        public async Task<IActionResult> AddRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                TempData["Error"] = "Rol adı boş olamaz.";
                return RedirectToAction("Roles");
            }

            string trimmed = roleName.Trim();
            if (await _roleManager.RoleExistsAsync(trimmed))
            {
                TempData["Error"] = "Bu rol zaten mevcut.";
                return RedirectToAction("Roles");
            }

            await _roleManager.CreateAsync(new IdentityRole<int>(trimmed));
            TempData["Success"] = "Rol eklendi.";
            return RedirectToAction("Roles");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null)
            {
                TempData["Error"] = "Rol bulunamadı.";
                return RedirectToAction("Roles");
            }

            if (role.Name == "Admin" || role.Name == "Teacher" || role.Name == "Student")
            {
                TempData["Error"] = "Temel sistem rolleri silinemez.";
                return RedirectToAction("Roles");
            }

            await _roleManager.DeleteAsync(role);
            TempData["Success"] = "Rol silindi.";
            return RedirectToAction("Roles");
        }

        [HttpGet]
        public async Task<IActionResult> UserRoles(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Users");
            }

            var allRoles = _roleManager.Roles.ToList();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = _mapper.Map<UserRoleViewModel>(user);

            foreach (var r in allRoles)
            {
                model.Roles.Add(new RoleCheckItem
                {
                    RoleName = r.Name,
                    Selected = userRoles.Contains(r.Name)
                });
            }

            ViewBag.IsSelf = user.Id == int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UserRoles(UserRoleViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Users");
            }

            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var currentRoles = await _userManager.GetRolesAsync(user);
            bool blockedSelfDemote = false;

            foreach (var item in model.Roles)
            {
                if (item.Selected && !currentRoles.Contains(item.RoleName))
                {
                    await _userManager.AddToRoleAsync(user, item.RoleName);
                }
                else if (!item.Selected && currentRoles.Contains(item.RoleName))
                {
                    if (user.Id == currentUserId && item.RoleName == "Admin")
                    {
                        blockedSelfDemote = true;
                        continue;
                    }
                    await _userManager.RemoveFromRoleAsync(user, item.RoleName);
                }
            }

            if (blockedSelfDemote)
            {
                TempData["Error"] = "Kendi hesabınızdan Admin rolünü kaldıramazsınız.";
            }
            else
            {
                TempData["Success"] = "Kullanıcı rolleri güncellendi.";
            }

            return RedirectToAction("Users");
        }

        public IActionResult Classrooms()
        {
            var classrooms = _classroomRepo.GetAll();
            return View(classrooms);
        }

        [HttpGet]
        public async Task<IActionResult> AddClassroom()
        {
            ViewBag.Teachers = await _userRepo.GetUsersByRoleAsync("Teacher");
            return View(new Classroom());
        }

        [HttpPost]
        public async Task<IActionResult> AddClassroom(Classroom model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teachers = await _userRepo.GetUsersByRoleAsync("Teacher");
                return View(model);
            }

            _classroomRepo.Add(model);
            TempData["Success"] = "Sınıf oluşturuldu.";
            return RedirectToAction("Classrooms");
        }

        [HttpGet]
        public async Task<IActionResult> EditClassroom(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom == null)
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Classrooms");
            }

            ViewBag.Teachers = await _userRepo.GetUsersByRoleAsync("Teacher");
            return View(classroom);
        }

        [HttpPost]
        public async Task<IActionResult> EditClassroom(Classroom model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teachers = await _userRepo.GetUsersByRoleAsync("Teacher");
                return View(model);
            }

            var existing = _classroomRepo.GetById(model.Id);
            if (existing == null)
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Classrooms");
            }

            existing.Name = model.Name;
            existing.TeacherId = model.TeacherId;
            _classroomRepo.Update(existing);
            TempData["Success"] = "Sınıf güncellendi.";
            return RedirectToAction("Classrooms");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteClassroom(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom == null)
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Classrooms");
            }

            _classroomRepo.Delete(id);
            TempData["Success"] = "Sınıf silindi.";
            return RedirectToAction("Classrooms");
        }

        public async Task<IActionResult> ClassroomStudents(int id)
        {
            var classroom = _classroomRepo.GetById(id);
            if (classroom == null)
            {
                TempData["Error"] = "Sınıf bulunamadı.";
                return RedirectToAction("Classrooms");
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
            return View(classroom);
        }

        [HttpPost]
        public IActionResult AddStudentToClass(int classroomId, List<int> studentIds)
        {
            if (studentIds == null || studentIds.Count == 0)
            {
                TempData["Error"] = "Lütfen en az bir öğrenci seçiniz.";
                return RedirectToAction("ClassroomStudents", new { id = classroomId });
            }

            foreach (var sid in studentIds)
            {
                _classroomRepo.AddStudent(classroomId, sid);
            }

            TempData["Success"] = "Seçilen öğrenciler sınıfa eklendi.";
            return RedirectToAction("ClassroomStudents", new { id = classroomId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveStudentFromClass(int classroomId, int studentId)
        {
            _classroomRepo.RemoveStudent(classroomId, studentId);
            TempData["Success"] = "Öğrenci sınıftan çıkarıldı.";
            return RedirectToAction("ClassroomStudents", new { id = classroomId });
        }

        public IActionResult Homeworks(string search)
        {
            var allHomeworks = _homeworkRepo.GetAll();
            var result = new List<Homework>();
            string query = string.IsNullOrWhiteSpace(search) ? "" : search.Trim().ToLower();

            foreach (var hw in allHomeworks)
            {
                if (!string.IsNullOrEmpty(query))
                {
                    bool matchTitle = hw.Title != null && hw.Title.ToLower().Contains(query);
                    bool matchClass = hw.Classroom != null && hw.Classroom.Name != null && hw.Classroom.Name.ToLower().Contains(query);
                    if (!matchTitle && !matchClass)
                    {
                        continue;
                    }
                }
                result.Add(hw);
            }

            ViewBag.Search = search;
            return View(result);
        }

        [HttpGet]
        public IActionResult AddHomework()
        {
            ViewBag.Classrooms = _classroomRepo.GetAll();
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
                ViewBag.Classrooms = _classroomRepo.GetAll();
                return View(model);
            }

            string fileName = null;
            string filePath = null;

            if (model.File != null && model.File.Length > 0)
            {
                if (model.File.Length > 500L * 1024 * 1024)
                {
                    ModelState.AddModelError("File", "Dosya boyutu en fazla 500 MB olabilir.");
                    ViewBag.Classrooms = _classroomRepo.GetAll();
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
            TempData["Success"] = "Ödev oluşturuldu.";
            return RedirectToAction("Homeworks");
        }

        [HttpGet]
        public IActionResult EditHomework(int id)
        {
            var hw = _homeworkRepo.GetById(id);
            if (hw == null)
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("Homeworks");
            }

            ViewBag.Classrooms = _classroomRepo.GetAll();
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
            if (existing == null)
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("Homeworks");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Classrooms = _classroomRepo.GetAll();
                ViewBag.HomeworkId = id;
                ViewBag.ExistingFileName = existing.FileName;
                ViewBag.ExistingFilePath = existing.FilePath;
                return View(model);
            }

            if (model.File != null && model.File.Length > 0)
            {
                if (model.File.Length > 500L * 1024 * 1024)
                {
                    ModelState.AddModelError("File", "Dosya boyutu en fazla 500 MB olabilir.");
                    ViewBag.Classrooms = _classroomRepo.GetAll();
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
            return RedirectToAction("Homeworks");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteHomework(int id)
        {
            var hw = _homeworkRepo.GetById(id);
            if (hw == null)
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("Homeworks");
            }

            _homeworkRepo.Delete(id);
            TempData["Success"] = "Ödev silindi.";
            return RedirectToAction("Homeworks");
        }

        public IActionResult HomeworkSubmissions(int id)
        {
            var hw = _homeworkRepo.GetById(id);
            if (hw == null)
            {
                TempData["Error"] = "Ödev bulunamadı.";
                return RedirectToAction("Homeworks");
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
            var students = _classroomRepo.GetStudentsInClass(classroomId);
            var result = new List<object>();

            foreach (var s in students)
            {
                result.Add(new { id = s.Id, fullName = s.FullName });
            }

            return Json(result);
        }
    }
}
