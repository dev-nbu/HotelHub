using System;
using System.Collections.Generic;
using System.Text;

namespace HotelHub.Services.Hotels {
    public interface IHotelRoomTypeService {
        Task<IReadOnlyList<HotelRoomTypeItem>> GetAllAsync(Guid hotelId, CancellationToken ct = default);

        // adds the room type to the hotel (Id = null) or changes the price of an added one; returns an error message or null
        Task<string?> SaveAsync(Guid hotelId, HotelRoomTypeInput input, CancellationToken ct = default);

        // removes a price added by mistake; only while the hotel has no rooms of that type; returns an error message or null
        Task<string?> DeleteAsync(Guid hotelId, Guid id, CancellationToken ct = default);
    }
}
