using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Internet_Programciligi.Models
{
    public class User : IdentityUser<int>
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad giriniz.")]
        public string FullName { get; set; }
    }
}
