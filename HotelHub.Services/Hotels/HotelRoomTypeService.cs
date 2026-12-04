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
                    hrt.PricePerNight,
                    hrt.IsActive,
                    db.Rooms.Count(r => r.HotelId == hrt.HotelId && r.RoomTypeId == hrt.RoomTypeId)
                ))
                .ToListAsync(ct);
        }

        public async Task<string?> SaveAsync(Guid hotelId, HotelRoomTypeInput input, CancellationToken ct = default) {
            if (input.RoomTypeId is not Guid roomTypeId || input.PricePerNight is not decimal price)
                return "Попълни типа и цената.";

            // edit: the price and the status of an existing row change (the type stays, even if it was deactivated since)
            if (input.Id != null) {
                var row = await db.HotelRoomTypes.FirstOrDefaultAsync(x => x.Id == input.Id && x.HotelId == hotelId, ct);
                if (row == null) return "Цената не е намерена.";

                row.PricePerNight = price;
                row.IsActive = input.IsActive;
                await db.SaveChangesAsync(ct);
                return null;
            }

            // add: the dropdown disables inactive types, but the form can still be sent with any id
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

        public async Task<string?> DeleteAsync(Guid hotelId, Guid id, CancellationToken ct = default) {
            var row = await db.HotelRoomTypes.FirstOrDefaultAsync(x => x.Id == id && x.HotelId == hotelId, ct);
            if (row == null) return "Цената не е намерена.";

            // rooms point to (hotel, room type) with Restrict: a type that has rooms can only be made inactive
            if (await db.Rooms.AnyAsync(r => r.HotelId == hotelId && r.RoomTypeId == row.RoomTypeId, ct))
                return "Има стаи от този тип. Направи го неактивен вместо това.";

            db.HotelRoomTypes.Remove(row);
            await db.SaveChangesAsync(ct);
            return null;
        }
    }
}
