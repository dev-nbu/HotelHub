using System.ComponentModel.DataAnnotations;

namespace HotelHub.Data.Models.Nomenclatures {
    public class RoomType : AuditableEntity {
        public Guid Id { get; set; }

        // short code shown in tables and reports (e.g. SGL, DBL)
        [MaxLength(20)]
        public required string Code { get; set; }

        [MaxLength(50)]
        public required string Name { get; set; }

        // inactive: kept for history, not offered for new hotel setups
        public bool IsActive { get; set; } = true;
    }
}
