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
        bool IsActive,
        // rooms of this type in the hotel: while there are any, the price cannot be deleted
        int RoomsCount);
}
