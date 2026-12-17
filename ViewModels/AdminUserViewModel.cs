using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.ViewModels
{
    public class AdminUserViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad giriniz.")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz.")]
        public string UserName { get; set; }

        [Display(Name = "Şifre")]
        public string Password { get; set; }

        [Display(Name = "Rol")]
        public string Role { get; set; }

        public List<string> Roles { get; set; } = new List<string>();
    }
}
