namespace HotelHub.Services.Hotels {
    public interface IHotelService {
        Task<IReadOnlyList<HotelListItem>> GetAllAsync(CancellationToken ct = default);
    }
}
