using System.Text.RegularExpressions;

namespace HotelHub.Web.Infrastructure {
    // Route values in URLs as lowercase words separated by dashes:
    // MealPlans -> meal-plans, RoomTypes -> room-types, Index -> index.
    // Used in route patterns as {controller:slugify}; registered in Program.cs.
    public partial class SlugifyParameterTransformer : IOutboundParameterTransformer {
        public string? TransformOutbound(object? value) =>
            value?.ToString() is { } s ? WordBoundary().Replace(s, "$1-$2").ToLowerInvariant() : null;

        // a lowercase letter or digit followed by an uppercase letter
        [GeneratedRegex("([a-z0-9])([A-Z])")]
        private static partial Regex WordBoundary();
    }
}
