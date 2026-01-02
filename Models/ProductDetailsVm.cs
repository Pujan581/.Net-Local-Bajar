namespace LocalBazar.Models;


    public class ProductDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int AvailableQuantity { get; set; }
        public string? CategoryName{ get; set; }

        // Owner info
        public string? OwnerProfilePicture { get; set; }
        public string? OwnerFullName { get; set; }
        public string? OwnerEmail { get; set; }
        public string? OwnerPhone { get; set; }
        public int OwnerId { get; set; }
        
        //For Location
        public string? OwnerCountry { get; set; }
        public string? OwnerDistrict { get; set; }
        public string? OwnerVillageMunicipality { get; set; }
    }

