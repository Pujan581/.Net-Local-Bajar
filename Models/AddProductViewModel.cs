using System.ComponentModel.DataAnnotations;

namespace LocalBazar.Models.ViewModels
{
    public class AddProductViewModel
    { 
      
            [Required, StringLength(100)]
            public string Name { get; set; }

            [StringLength(500)]
            public string Description { get; set; }

        
            public decimal Price { get; set; }

            [Range(1, 10000)]
            public int Quantity { get; set; }

            [Required]
            public int CategoryId { get; set; }

            public IFormFile ImageFile { get; set; }

            public int Id { get; set; }
            public string? ImageUrl { get; set; }
        

    }
}