using System;
using System.Collections.Generic;
using System.Text;

namespace HotelHub.Services.Hotels {
    public interface IHotelRoomTypeService {
        Task<IReadOnlyList<HotelRoomTypeItem>> GetAllAsync(Guid hotelId, CancellationToken ct = default);
    }
}
