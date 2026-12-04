using HotelHub.Data;
using HotelHub.Data.Models.Hotels;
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

        public async Task<string?> SaveAsync(Guid hotelId, HotelRoomTypeInput input, CancellationToken ct = default) {
            if (input.RoomTypeId is not Guid roomTypeId || input.PricePerNight is not decimal price)
                return "Попълни типа и цената.";

            // the dropdown disables inactive types, but the form can still be sent with any id
            var roomType = await db.RoomTypes.AsNoTracking().FirstOrDefaultAsync(t => t.Id == roomTypeId, ct);
            if (roomType is null) return "Непознат тип стая.";
            if (!roomType.IsActive) return "Типът е неактивен.";

            // one row per hotel and room type; the dropdown disables added ones, checked again here
            if (await db.HotelRoomTypes.AnyAsync(x => x.HotelId == hotelId && x.RoomTypeId == roomTypeId, ct))
                return "Този тип вече е добавен.";

            db.HotelRoomTypes.Add(new HotelRoomType { HotelId = hotelId, RoomTypeId = roomTypeId, PricePerNight = price });

            await db.SaveChangesAsync(ct);
            return null;
        }
    }
}
