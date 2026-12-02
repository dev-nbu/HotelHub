using HotelHub.Data.Configurations;
using HotelHub.Data.Configurations.Auth;
using HotelHub.Data.Models;
using HotelHub.Data.Models.Auth;
using HotelHub.Data.Models.Booking;
using HotelHub.Data.Models.Hotels;
using HotelHub.Data.Models.Nomenclatures;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HotelHub.Data {
    // ICurrentUser is optional: without it (seed, tests) audit fields are set to SystemUser.Id
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUser? currentUser = null)
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options) {

        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Hotel> Hotels => Set<Hotel>();
        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        public DbSet<MealPlan> MealPlans => Set<MealPlan>();
        public DbSet<HotelRoomType> HotelRoomTypes => Set<HotelRoomType>();
        public DbSet<HotelMealPlan> HotelMealPlans => Set<HotelMealPlan>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Reservation> Reservations => Set<Reservation>();

        // ---------- audit: filled automatically on every save ----------
        public override int SaveChanges(bool acceptAllChangesOnSuccess) {
            ApplyAudit();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default) {
            ApplyAudit();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyAudit() {
            var now = DateTime.UtcNow;
            // no logged-in user (seeder, background job): the record is attributed to the system
            var userId = currentUser?.UserId ?? SystemUser.Id;
            foreach (var entry in ChangeTracker.Entries<AuditableEntity>()) {
                if (entry.State == EntityState.Added) {
                    // values set explicitly (e.g. on import) are kept
                    if (entry.Entity.CreatedAt == default) entry.Property(x => x.CreatedAt).CurrentValue = now;
                    if (entry.Entity.CreatedById == Guid.Empty) entry.Property(x => x.CreatedById).CurrentValue = userId;
                    // new record: the last modification is the creation itself
                    entry.Property(x => x.ModifiedAt).CurrentValue = entry.Entity.CreatedAt;
                    entry.Property(x => x.ModifiedById).CurrentValue = entry.Entity.CreatedById;
                }
                else if (entry.State == EntityState.Modified) {
                    // set through the entry so they are marked as modified even without DetectChanges
                    entry.Property(x => x.ModifiedAt).CurrentValue = now;
                    entry.Property(x => x.ModifiedById).CurrentValue = userId;
                    // creation info is never overwritten
                    entry.Property(x => x.CreatedAt).IsModified = false;
                    entry.Property(x => x.CreatedById).IsModified = false;
                }
            }
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder builder) {
            // all prices: decimal(10,2)
            builder.Properties<decimal>().HavePrecision(10, 2);

            // all DateTime values are stored in UTC and marked as UTC when read
            builder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
            builder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
        }

        protected override void OnModelCreating(ModelBuilder builder) {
            // Identity configuration must come first
            base.OnModelCreating(builder);

            // Identity tables in the auth schema
            builder.ConfigureAuthSchema();

            // every IEntityTypeConfiguration<T> from the Configurations folder
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // our tables: Restrict (a referenced record cannot be deleted)
            // behaviour set explicitly with OnDelete (e.g. SetNull for Person → User) is left as is
            foreach (var fk in builder.Model.GetEntityTypes()
                         .Where(t => typeof(AuditableEntity).IsAssignableFrom(t.ClrType))
                         .SelectMany(t => t.GetForeignKeys())
                         .Where(fk => ((IConventionForeignKey)fk).GetDeleteBehaviorConfigurationSource() != ConfigurationSource.Explicit))
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            // last, after all other configuration
            builder.ApplyNamingConventions();
        }
    }
}
