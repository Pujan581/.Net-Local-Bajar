using System.ComponentModel.DataAnnotations;

namespace LocalBazar.Entities
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        [Required]
        public int AvailableQuantity { get; set; }
        [Required]
        public bool IsActive { get; set; } = true;
        [Required]
        public int CategoryId { get; set; }
        public ProductCategory Category { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}