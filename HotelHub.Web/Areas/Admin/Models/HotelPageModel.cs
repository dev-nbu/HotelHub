using HotelHub.Services.Hotels;
using HotelHub.Services.Nomenclatures;

namespace HotelHub.Web.Areas.Admin.Models
{
    // the hotel page (/Admin/Hotels/New and /Admin/Hotels/Details/{id})
    // Input: what the form shows (the user's values after a failed save)
    // Saved: the hotel as stored, for the page header; null for a new hotel
    public record HotelPageModel(HotelInput Input, HotelInput? Saved, string Tab)
    {
        public const string General = "general";
        public const string Prices = "prices";
        public const string Meals = "meals";

        // tab key in the URL (?tab=...) and its label
        public static readonly IReadOnlyList<(string Key, string Label)> Tabs = [
            (General, "Основни данни"),
            (Prices, "Цени на стаи"),
            ("rooms", "Стаи"),
            (Meals, "Изхранване"),
            ("staff", "Служители"),
        ];

        // the "Цени на стаи" tab; loaded only when that tab is open
        public IReadOnlyList<HotelRoomTypeItem> HotelRoomTypes { get; init; } = [];
        public IReadOnlyList<NomenclatureItem> RoomTypesOptions { get; init; } = [];

        // the form in the prices drawer: empty (add), a row's values (edit) or the user's values after a failed save
        public HotelRoomTypeInput PriceInput { get; init; } = new();

        // the drawer is open when the page loads (?add=true, ?edit={id} or returned with errors)
        public bool PriceDrawerOpen { get; init; }

        // the "Изхранване" tab; loaded only when that tab is open
        public IReadOnlyList<HotelMealPlanItem> HotelMealPlans { get; init; } = [];
        public IReadOnlyList<NomenclatureItem> MealPlansOptions { get; init; } = [];

        // the form in the meals drawer: empty (add), a row's values (edit) or the user's values after a failed save
        public HotelMealPlanInput MealInput { get; init; } = new();

        // the drawer is open when the page loads (?add=true, ?edit={id} or returned with errors)
        public bool MealDrawerOpen { get; init; }

        public bool IsNew => Saved is null;

        // unknown or missing ?tab= falls back to the first tab
        public static string NormalizeTab(string? tab) =>
            Tabs.Any(t => t.Key == tab) ? tab! : General;
    }
}