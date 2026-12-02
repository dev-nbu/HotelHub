namespace HotelHub.Services.Hotels {
    public interface IHotelService {
        Task<IReadOnlyList<HotelListItem>> GetAllAsync(CancellationToken ct = default);

        // the hotel as form data; null when it does not exist
        Task<HotelInput?> GetAsync(Guid id, CancellationToken ct = default);

        // creates when input.Id is null, otherwise updates; returns the hotel id, or null when it does not exist
        Task<Guid?> SaveAsync(HotelInput input, CancellationToken ct = default);
    }
}
