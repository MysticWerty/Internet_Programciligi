using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.Models
{
    public class Homework
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık giriniz.")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama giriniz.")]
        public string Description { get; set; }

        [Display(Name = "Son Teslim Tarihi")]
        public DateTime DueDate { get; set; }

        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; }

        public int? StudentId { get; set; }
        public User Student { get; set; }

        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
