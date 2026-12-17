using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.Models
{
    public class HomeworkSubmission
    {
        public int Id { get; set; }

        public int HomeworkId { get; set; }
        public Homework Homework { get; set; }

        public int StudentId { get; set; }
        public User Student { get; set; }

        [Display(Name = "Not (Opsiyonel)")]
        public string Note { get; set; }

        public string FileName { get; set; }
        public string FilePath { get; set; }

        public DateTime SubmittedAt { get; set; }
    }
}
