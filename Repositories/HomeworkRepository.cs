using Internet_Programciligi.Data;
using Internet_Programciligi.Models;
using Microsoft.EntityFrameworkCore;

namespace Internet_Programciligi.Repositories
{
    public class HomeworkRepository
    {
        private readonly AppDbContext _context;

        public HomeworkRepository(AppDbContext context)
        {
            _context = context;
        }

        public Homework GetById(int id)
        {
            return _context.Homeworks
                .Include(h => h.Classroom)
                .ThenInclude(c => c.Teacher)
                .Include(h => h.Student)
                .FirstOrDefault(h => h.Id == id);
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

        public void Delete(int id)
        {
            var hw = _context.Homeworks.Find(id);
            if (hw != null)
            {
                _context.Homeworks.Remove(hw);
                _context.SaveChanges();
            }
        }
    }
}
