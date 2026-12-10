namespace HotelHub.Services.Hotels
{
    public record HotelMealPlanItem(
        Guid Id,
        Guid HotelId,
        Guid MealPlanId,
        string MealPlanCode,
        string MealPlanName,
        decimal AdultPrice,
        decimal ChildPrice,
        // reservations using this meal plan in the hotel: while there are any, it cannot be deleted
        int ReservationsCount);
}