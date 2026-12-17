using Internet_Programciligi.Data;
using Internet_Programciligi.Models;
using Microsoft.EntityFrameworkCore;

namespace Internet_Programciligi.Repositories
{
    public class SubmissionRepository
    {
        private readonly AppDbContext _context;

        public SubmissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public HomeworkSubmission GetByHomeworkAndStudent(int hwId, int studentId)
        {
            return _context.HomeworkSubmissions
                .FirstOrDefault(s => s.HomeworkId == hwId && s.StudentId == studentId);
        }

        public List<HomeworkSubmission> GetByHomeworkId(int hwId)
        {
            return _context.HomeworkSubmissions
                .Include(s => s.Student)
                .Where(s => s.HomeworkId == hwId)
                .OrderByDescending(s => s.SubmittedAt)
                .ToList();
        }

        public List<HomeworkSubmission> GetByStudentId(int studentId)
        {
            return _context.HomeworkSubmissions
                .Where(s => s.StudentId == studentId)
                .ToList();
        }

        public void SaveOrUpdate(HomeworkSubmission s)
        {
            if (s.Id == 0)
            {
                _context.HomeworkSubmissions.Add(s);
            }
            else
            {
                _context.HomeworkSubmissions.Update(s);
            }
            _context.SaveChanges();
        }
    }
}
