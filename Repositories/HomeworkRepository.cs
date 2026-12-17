using Internet_Programciligi.Data;
using Internet_Programciligi.Models;
using Microsoft.EntityFrameworkCore;

namespace Internet_Programciligi.Repositories
{
    public class HomeworkRepository
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public HomeworkRepository(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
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

        public List<Homework> GetAll()
        {
            return _context.Homeworks
                .Include(h => h.Classroom)
                .ThenInclude(c => c.Teacher)
                .Include(h => h.Student)
                .ToList();
        }

        public Homework GetById(int id)
        {
            return _context.Homeworks
                .Include(h => h.Classroom)
                .ThenInclude(c => c.Teacher)
                .Include(h => h.Student)
                .FirstOrDefault(h => h.Id == id);
        }

        public int CountByClassroomId(int classroomId)
        {
            return _context.Homeworks.Count(h => h.ClassroomId == classroomId);
        }

        public List<Homework> GetByClassroomId(int classroomId)
        {
            return _context.Homeworks
                .Include(h => h.Student)
                .Where(h => h.ClassroomId == classroomId)
                .ToList();
        }

        public List<Homework> GetForStudent(int studentId, List<int> classIds)
        {
            return _context.Homeworks
                .Include(h => h.Classroom)
                .Where(h => classIds.Contains(h.ClassroomId) && (h.StudentId == null || h.StudentId == studentId))
                .ToList();
        }

        public void Add(Homework h)
        {
            _context.Homeworks.Add(h);
            _context.SaveChanges();
        }

        public void Update(Homework h)
        {
            _context.Homeworks.Update(h);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var submissions = _context.HomeworkSubmissions.Where(s => s.HomeworkId == id).ToList();
            foreach (var sub in submissions)
            {
                DeleteDiskFile(sub.FilePath);
                _context.HomeworkSubmissions.Remove(sub);
            }

            var hw = _context.Homeworks.Find(id);
            if (hw != null)
            {
                DeleteDiskFile(hw.FilePath);
                _context.Homeworks.Remove(hw);
            }
            _context.SaveChanges();
        }
    }
}
