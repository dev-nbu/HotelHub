using HotelHub.Data.Models.Hotels;
using Microsoft.EntityFrameworkCore;

namespace HotelHub.Data.Seeding {
    // create own company in the database if there is none, using the data from appsettings.json
    public static class CompanySeeder {
        public static async Task SeedAsync(ApplicationDbContext db, CompanySettings? settings, CancellationToken ct = default) {
            if (await db.Companies.AnyAsync(ct))
                return;

            if (string.IsNullOrWhiteSpace(settings?.Name) || string.IsNullOrWhiteSpace(settings.EIK))
                throw new InvalidOperationException(
                    "В базата няма фирма. Попълнете Company:Name и Company:EIK в настройките (appsettings).");

            var eik = settings.EIK.Trim();
            if (eik.Length is not (9 or 13) || !eik.All(char.IsAsciiDigit))
                throw new InvalidOperationException("Company:EIK в настройките трябва да е 9 или 13 цифри.");

            db.Companies.Add(new Company {
                Name = settings.Name.Trim(),
                EIK = eik,
                Address = settings.Address,
                Phone = settings.Phone,
                Email = settings.Email
            });

            await db.SaveChangesAsync(ct);
        }
    }
}
