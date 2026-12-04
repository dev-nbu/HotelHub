using HotelHub.Services.Hotels;

namespace HotelHub.Web.Areas.Admin.Models {
    // the hotel page (/Admin/Hotels/New and /Admin/Hotels/Details/{id})
    // Input: what the form shows (the user's values after a failed save)
    // Saved: the hotel as stored, for the page header; null for a new hotel
    public record HotelPageModel(HotelInput Input, HotelInput? Saved, string Tab) {
        public const string General = "general";

        // tab key in the URL (?tab=...) and its label
        public static readonly IReadOnlyList<(string Key, string Label)> Tabs = [
            (General, "Основни данни"),
            ("prices", "Цени на стаи"),
            ("rooms", "Стаи"),
            ("meals", "Изхранване"),
            ("staff", "Служители"),
        ];

        public bool IsNew => Saved is null;

        // unknown or missing ?tab= falls back to the first tab
        public static string NormalizeTab(string? tab) =>
            Tabs.Any(t => t.Key == tab) ? tab! : General;
    }
}
