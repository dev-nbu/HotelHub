namespace HotelHub.Data.Models {
    /// <summary>
    /// Audit fields for all our tables (not Identity). Filled automatically in ApplicationDbContext.SaveChanges.
    /// </summary>
    public abstract class AuditableEntity {
        // UTC
        public DateTime CreatedAt { get; set; }

        // no FK → column CreatedBy_ID; SystemUser.Id when there is no logged-in user
        public Guid CreatedById { get; set; }

        // UTC; equals CreatedAt for a new record
        public DateTime ModifiedAt { get; set; }

        // no FK → column ModifiedBy_ID; equals CreatedById for a new record
        public Guid ModifiedById { get; set; }
    }
}
