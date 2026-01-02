using System.ComponentModel.DataAnnotations;

namespace LocalBazar.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string Salt { get; set; }

        public string LocationCountry { get; set; }
        public string LocationDistrict { get; set; }
        public string LocationVillageMunicipality { get; set; }

        public string ProfilePictureUrl { get; set; }
        public string PhoneNumber { get; set; }
        
        public ICollection<Product> Products { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}