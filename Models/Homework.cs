using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.Models
{
    public class Homework
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; } = null!;

        public int? StudentId { get; set; }
        public User? Student { get; set; }
    }
}
