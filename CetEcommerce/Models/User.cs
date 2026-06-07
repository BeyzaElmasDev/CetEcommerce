using System.ComponentModel.DataAnnotations;

namespace CetECommerce.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta formatı.")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        public string NameSurname { get; set; }
        
        public string Role { get; set; } = "Customer";
    }
}