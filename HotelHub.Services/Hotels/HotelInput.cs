using System.ComponentModel.DataAnnotations;

namespace HotelHub.Services.Hotels {
    // the hotel form: create (Id = null) or edit
    // values are trimmed on bind; optional fields left empty become null
    public class HotelInput {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(100, ErrorMessage = "Името е до 100 символа.")]
        public string Name { get; set => field = value?.Trim() ?? ""; } = "";

        [Required(ErrorMessage = "Градът е задължителен.")]
        [StringLength(100, ErrorMessage = "Градът е до 100 символа.")]
        public string City { get; set => field = value?.Trim() ?? ""; } = "";

        [StringLength(200, ErrorMessage = "Адресът е до 200 символа.")]
        public string? Address { get; set => field = Clean(value); }

        [Range(1, 5, ErrorMessage = "Звездите са от 1 до 5.")]
        public int? Stars { get; set; }

        [StringLength(20, ErrorMessage = "Телефонът е до 20 символа.")]
        public string? Phone { get; set => field = Clean(value); }
        public bool IsActive { get; set; } = true;

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
