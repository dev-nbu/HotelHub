using HotelHub.Data;
using HotelHub.Data.Models.Hotels;
using Microsoft.EntityFrameworkCore;

namespace HotelHub.Services.Hotels {
    public class HotelService(ApplicationDbContext db) : IHotelService {
        public async Task<IReadOnlyList<HotelListItem>> GetAllAsync(CancellationToken ct = default) =>
            await db.Hotels.AsNoTracking()
                .OrderBy(h => h.City).ThenBy(h => h.Name)
                .Select(h => new HotelListItem(
                    h.Id,
                    h.Name,
                    h.City,
                    h.Stars,
                    h.Phone,
                    db.Rooms.Count(r => r.HotelId == h.Id),
                    h.IsActive
                 ))
                 .ToListAsync(ct);

        public Task<HotelInput?> GetAsync(Guid id, CancellationToken ct = default) =>
            db.Hotels.AsNoTracking()
                .Where(h => h.Id == id)
                .Select(h => new HotelInput {
                    Id = h.Id,
                    Name = h.Name,
                    City = h.City,
                    Address = h.Address,
                    Stars = h.Stars,
                    Phone = h.Phone,
                    IsActive = h.IsActive,
                })
                .FirstOrDefaultAsync(ct);

        public async Task<Guid?> SaveAsync(HotelInput input, CancellationToken ct = default) {
            Hotel? hotel;
            if (input.Id is Guid id) {
                hotel = await db.Hotels.FirstOrDefaultAsync(h => h.Id == id, ct);
                if (hotel is null) return null;
            }
            else {
                // one installation = one company (created by CompanySeeder), so new hotels belong to it
                var companyId = await db.Companies.Select(c => c.Id).SingleAsync(ct);
                hotel = new Hotel { CompanyId = companyId, Name = input.Name, City = input.City };
                db.Hotels.Add(hotel);
            }

            hotel.Name = input.Name;
            hotel.City = input.City;
            hotel.Address = input.Address;
            hotel.Stars = input.Stars;
            hotel.Phone = input.Phone;
            hotel.IsActive = input.IsActive;
            await db.SaveChangesAsync(ct);

            return hotel.Id;
        }
    }
}
