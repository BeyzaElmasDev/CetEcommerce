using System.ComponentModel.DataAnnotations;

namespace CetECommerce.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Ürün adı 2-200 karakter olmalıdır.")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
        [Range(0.01, 100000, ErrorMessage = "Fiyat 0.01 ile 100.000 TL arasında olmalıdır.")]
        public decimal Price { get; set; }
        
        public string? ImageUrl { get; set; }
        
        [Required(ErrorMessage = "Lütfen bir kategori seçiniz.")]
        public int CategoryId { get; set; }
        
        public Category? Category { get; set; }
        public List<Comment>? Comments { get; set; }
    }
}