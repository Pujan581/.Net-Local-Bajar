using LocalBazar.Data;
using LocalBazar.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocalBazar.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.Migrate();

            if (!context.Countries.Any())
            {
                var nepal = new Country { Name = "Nepal" };
                context.Countries.Add(nepal);
                context.SaveChanges();

                // NOTE: full 77-district seeding should be added here. Example with a few:
                var districts = new[] {
                    new District { Name = "Jhapa", CountryId = nepal.Id },
                    new District { Name = "Kathmandu", CountryId = nepal.Id },
                    new District { Name = "Lalitpur", CountryId = nepal.Id }
                };
                context.Districts.AddRange(districts);
                context.SaveChanges();
            }
        }
    }
}