using HotelHub.Data.Models.Nomenclatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelHub.Data.Configurations.Nomenclatures {
    public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType> {
        public void Configure(EntityTypeBuilder<RoomType> e) {
            e.ToTable("RoomTypes", "nom");
            e.Property(x => x.Code).IsUnicode(false);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasIndex(x => x.Name).IsUnique();
        }
    }
}
