using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.Models
{
    public class Classroom
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Sınıf adı zorunludur.")]
        public string Name { get; set; } = string.Empty;

        public int TeacherId { get; set; }
        public User Teacher { get; set; } = null!;

        public ICollection<ClassroomStudent> ClassroomStudents { get; set; } = new List<ClassroomStudent>();
        public ICollection<Homework> Homeworks { get; set; } = new List<Homework>();
    }
}
