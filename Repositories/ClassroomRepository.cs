using Internet_Programciligi.Data;
using Internet_Programciligi.Models;
using Microsoft.EntityFrameworkCore;

namespace Internet_Programciligi.Repositories
{
    public class ClassroomRepository
    {
        private readonly AppDbContext _context;

        public ClassroomRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Classroom> GetByTeacherId(int teacherId)
        {
            return _context.Classrooms.Where(c => c.TeacherId == teacherId).ToList();
        }

        public Classroom GetById(int id)
        {
            return _context.Classrooms.Include(c => c.Teacher).FirstOrDefault(c => c.Id == id);
        }

        public void Add(Classroom c)
        {
            _context.Classrooms.Add(c);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var classroom = _context.Classrooms.Find(id);
            if (classroom != null)
            {
                var students = _context.ClassroomStudents.Where(cs => cs.ClassroomId == id).ToList();
                foreach (var cs in students)
                {
                    _context.ClassroomStudents.Remove(cs);
                }

                var homeworks = _context.Homeworks.Where(h => h.ClassroomId == id).ToList();
                foreach (var h in homeworks)
                {
                    _context.Homeworks.Remove(h);
                }

                _context.Classrooms.Remove(classroom);
                _context.SaveChanges();
            }
        }

        public List<User> GetStudentsInClass(int classroomId)
        {
            var records = _context.ClassroomStudents
                .Include(cs => cs.Student)
                .Where(cs => cs.ClassroomId == classroomId)
                .ToList();

            var students = new List<User>();
            foreach (var item in records)
            {
                students.Add(item.Student);
            }
            return students;
        }

        public void AddStudent(int classroomId, int studentId)
        {
            bool exists = _context.ClassroomStudents.Any(cs => cs.ClassroomId == classroomId && cs.StudentId == studentId);
            if (!exists)
            {
                var record = new ClassroomStudent
                {
                    ClassroomId = classroomId,
                    StudentId = studentId
                };
                _context.ClassroomStudents.Add(record);
                _context.SaveChanges();
            }
        }

        public void RemoveStudent(int classroomId, int studentId)
        {
            var record = _context.ClassroomStudents.FirstOrDefault(cs => cs.ClassroomId == classroomId && cs.StudentId == studentId);
            if (record != null)
            {
                _context.ClassroomStudents.Remove(record);
                _context.SaveChanges();
            }
        }

        public List<Classroom> GetClassesByStudentId(int studentId)
        {
            var records = _context.ClassroomStudents
                .Include(cs => cs.Classroom)
                .ThenInclude(c => c.Teacher)
                .Where(cs => cs.StudentId == studentId)
                .ToList();

            var classes = new List<Classroom>();
            foreach (var item in records)
            {
                classes.Add(item.Classroom);
            }
            return classes;
        }
    }
}
