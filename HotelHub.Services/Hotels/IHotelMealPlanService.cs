namespace HotelHub.Services.Hotels
{
    public interface IHotelMealPlanService
    {
        Task<IReadOnlyList<HotelMealPlanItem>> GetAllAsync(Guid hotelId, CancellationToken ct = default);

        // adds the meal plan to the hotel or changes the prices of an added one
        Task<string?> SaveAsync(Guid hotelId, HotelMealPlanInput input, CancellationToken ct = default);

        // removes a meal plan added by mistake when the hotel has no reservations with it
        Task<string?> DeleteAsync(Guid hotelId, Guid id, CancellationToken ct = default);
    }
}