using HotelHub.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHub.Services.Hotels {
    public class HotelRoomTypeService(ApplicationDbContext db) : IHotelRoomTypeService {
        public async Task<IReadOnlyList<HotelRoomTypeItem>> GetAllAsync(Guid hotelId, CancellationToken ct = default) {
            return await db.HotelRoomTypes.AsNoTracking()
                .Where(hrt => hrt.HotelId == hotelId)
                .OrderBy(hrt => hrt.RoomType.Code)
                .Select(hrt => new HotelRoomTypeItem(
                    hrt.Id,
                    hrt.HotelId,
                    hrt.RoomTypeId,
                    hrt.RoomType.Code,
                    hrt.RoomType.Name,
                    hrt.PricePerNight
                ))
                .ToListAsync(ct);
        }
    }
}
