using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.Models
{
    public class Classroom
    {
        public int Id { get; set; }

        [Display(Name = "Sınıf Adı")]
        [Required(ErrorMessage = "Sınıf adı giriniz.")]
        public string Name { get; set; }

        public int TeacherId { get; set; }
        public User Teacher { get; set; }
    }
}
