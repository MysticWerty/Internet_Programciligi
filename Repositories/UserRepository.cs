using Internet_Programciligi.Data;
using Internet_Programciligi.Models;
using Microsoft.AspNetCore.Identity;

namespace Internet_Programciligi.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IWebHostEnvironment _env;

        public UserRepository(AppDbContext context, UserManager<User> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        private void DeleteDiskFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                string physicalPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User GetById(int id)
        {
            return _context.Users.Find(id);
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            var users = await _userManager.GetUsersInRoleAsync(role);
            return users.ToList();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return;
            }

            var studentEnrollments = _context.ClassroomStudents.Where(cs => cs.StudentId == id).ToList();
            foreach (var cs in studentEnrollments)
            {
                _context.ClassroomStudents.Remove(cs);
            }

            var studentSubmissions = _context.HomeworkSubmissions.Where(s => s.StudentId == id).ToList();
            foreach (var sub in studentSubmissions)
            {
                DeleteDiskFile(sub.FilePath);
                _context.HomeworkSubmissions.Remove(sub);
            }

            var studentHomeworks = _context.Homeworks.Where(h => h.StudentId == id).ToList();
            foreach (var h in studentHomeworks)
            {
                var hwSubmissions = _context.HomeworkSubmissions.Where(s => s.HomeworkId == h.Id).ToList();
                foreach (var sub in hwSubmissions)
                {
                    DeleteDiskFile(sub.FilePath);
                    _context.HomeworkSubmissions.Remove(sub);
                }
                DeleteDiskFile(h.FilePath);
                _context.Homeworks.Remove(h);
            }

            var teacherClasses = _context.Classrooms.Where(c => c.TeacherId == id).ToList();
            foreach (var c in teacherClasses)
            {
                var classStudents = _context.ClassroomStudents.Where(cs => cs.ClassroomId == c.Id).ToList();
                foreach (var cs in classStudents)
                {
                    _context.ClassroomStudents.Remove(cs);
                }

                var classHomeworks = _context.Homeworks.Where(h => h.ClassroomId == c.Id).ToList();
                foreach (var h in classHomeworks)
                {
                    var hwSubmissions = _context.HomeworkSubmissions.Where(s => s.HomeworkId == h.Id).ToList();
                    foreach (var sub in hwSubmissions)
                    {
                        DeleteDiskFile(sub.FilePath);
                        _context.HomeworkSubmissions.Remove(sub);
                    }
                    DeleteDiskFile(h.FilePath);
                    _context.Homeworks.Remove(h);
                }

                _context.Classrooms.Remove(c);
            }

            _context.SaveChanges();
            await _userManager.DeleteAsync(user);
        }
    }
}
