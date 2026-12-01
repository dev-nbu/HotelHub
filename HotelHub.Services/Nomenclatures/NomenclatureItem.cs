namespace HotelHub.Services.Nomenclatures {
    // row of a nomenclature list (room types, meal plans)
    public record NomenclatureItem(
        Guid Id,
        string Code,
        string Name,
        bool IsActive);
}
