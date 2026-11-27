using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.ViewModels
{
    public class HomeworkViewModel
    {
        [Display(Name = "Ödev Başlığı")]
        [Required(ErrorMessage = "Başlık giriniz.")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama giriniz.")]
        public string Description { get; set; }

        [Display(Name = "Son Teslim Tarihi")]
        [Required(ErrorMessage = "Teslim tarihi giriniz.")]
        public DateTime DueDate { get; set; }

        [Display(Name = "Sınıf")]
        [Required(ErrorMessage = "Sınıf seçiniz.")]
        public int ClassroomId { get; set; }

        [Display(Name = "Öğrenci")]
        public int? StudentId { get; set; }

        [Display(Name = "Dosya (Opsiyonel, maks. 500 MB)")]
        public IFormFile File { get; set; }
    }
}
