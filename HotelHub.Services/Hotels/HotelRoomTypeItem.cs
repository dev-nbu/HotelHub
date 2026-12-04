using System;
using System.Collections.Generic;
using System.Text;

namespace HotelHub.Services.Hotels {
    public record HotelRoomTypeItem(
        Guid Id,
        Guid HotelId,
        Guid RoomTypeId,
        string RoomTypeCode,
        string RoomTypeName,
        decimal PricePerNight,
        bool IsActive);
}
