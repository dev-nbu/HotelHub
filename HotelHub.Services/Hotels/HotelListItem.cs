namespace HotelHub.Services.Hotels {
    public record HotelListItem(
        Guid Id,
        string Name,
        string City,
        int? Stars,
        string? Phone,
        int RoomsCount,
        bool IsActive);
}
