using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.ViewModels
{
    public class HomeworkCreateViewModel
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

        [Required(ErrorMessage = "Sınıf seçimi zorunludur.")]
        public int ClassroomId { get; set; }

        public int? StudentId { get; set; }
    }
}
