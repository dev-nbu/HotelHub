namespace HotelHub.Services.Hotels {
    // ред от списъка с хотели: само това, което се показва
    public record HotelListItem(
        Guid Id,
        string Name,
        string City,
        int? Stars,
        string? Phone,
        int RoomsCount);
}
