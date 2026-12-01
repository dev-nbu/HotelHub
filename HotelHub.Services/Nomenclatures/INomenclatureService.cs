namespace HotelHub.Services.Nomenclatures {
    public interface INomenclatureService {
        Task<IReadOnlyList<NomenclatureItem>> GetRoomTypesAsync(CancellationToken ct = default);
        Task<IReadOnlyList<NomenclatureItem>> GetMealPlansAsync(CancellationToken ct = default);
    }
}
