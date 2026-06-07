using System.ComponentModel.DataAnnotations;

namespace CetECommerce.Models
{
    public class Comment
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Yorum boş bırakılamaz.")]
        [StringLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir.")]
        public string Content { get; set; }
        
        [Required]
        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        public int Rating { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string UserEmail { get; set; }
    }
}