using System;
using System.Collections.Generic;
using System.Text;

namespace HotelHub.Services.Hotels {
    public interface IHotelRoomTypeService {
        Task<IReadOnlyList<HotelRoomTypeItem>> GetAllAsync(Guid hotelId, CancellationToken ct = default);

        // adds the room type to the hotel; returns an error message or null
        Task<string?> SaveAsync(Guid hotelId, HotelRoomTypeInput input, CancellationToken ct = default);
    }
}
