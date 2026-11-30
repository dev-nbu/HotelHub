using HotelHub.Data;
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
                    db.Rooms.Count(r => r.HotelId == h.Id)))
                .ToListAsync(ct);
    }
}
