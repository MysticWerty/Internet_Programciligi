using System.ComponentModel.DataAnnotations;

namespace Internet_Programciligi.Models
{
    public class User
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad giriniz.")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz.")]
        public string Username { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre giriniz.")]
        public string Password { get; set; }

        [Display(Name = "Rol")]
        [Required(ErrorMessage = "Rol seçiniz.")]
        public string Role { get; set; }
    }
}
