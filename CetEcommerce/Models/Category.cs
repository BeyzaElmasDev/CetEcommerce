using System.ComponentModel.DataAnnotations;

namespace CetECommerce.Models
{
    public class Category
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Kategori adı 2-100 karakter olmalıdır.")]
        public string Name { get; set; }
        
        public List<Product>? Products { get; set; }
    }
}