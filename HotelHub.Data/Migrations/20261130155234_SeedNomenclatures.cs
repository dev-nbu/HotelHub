using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHub.Data.Migrations
{
    // Starter nomenclatures, inserted once. They are not part of the model (no HasData),
    // so the admin can edit or deactivate them later without EF overwriting the changes.
    /// <inheritdoc />
    public partial class SeedNomenclatures : Migration
    {
        // fixed values: a migration must produce the same rows on every database
        // (migrations do not go through SaveChanges, so audit fields are set here)
        private static readonly Guid System = new("00000000-0000-0000-0000-000000000001"); // SystemUser.Id
        private static readonly DateTime SeededAt = new(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc);

        private static readonly string[] Columns =
            ["ID", "Code", "Name", "IsActive", "CreatedAt", "CreatedBy_ID", "ModifiedAt", "ModifiedBy_ID"];

        private static readonly (Guid Id, string Code, string Name)[] RoomTypes =
        [
            (new("4b4f51fb-6f35-45c8-9b40-91154b6febec"), "SGL", "Единична"),
            (new("e6b91af6-faef-4e22-8870-c4ae4f5e8bb7"), "DBL", "Двойна"),
            (new("018490d9-90d4-4804-8a5d-c1837e99a99c"), "STU", "Студио"),
            (new("6236169f-6b4d-4706-b7d5-2946b583e665"), "APT", "Апартамент"),
        ];

        private static readonly (Guid Id, string Code, string Name)[] MealPlans =
        [
            (new("fa46f1d8-78ed-46f9-b36b-f8ba24e352e3"), "RO", "Само нощувка"),
            (new("19bf12c1-38de-4870-9446-097bf3fe2c6a"), "BB", "Закуска"),
            (new("e5a68099-5f8e-40fd-9788-f2a29f1fe785"), "HB", "Закуска и вечеря"),
            (new("c4154247-95e6-4bf0-a5f5-d5b783f305a2"), "AI", "All Inclusive"),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            Insert(migrationBuilder, "RoomTypes", RoomTypes);
            Insert(migrationBuilder, "MealPlans", MealPlans);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            Delete(migrationBuilder, "RoomTypes", RoomTypes);
            Delete(migrationBuilder, "MealPlans", MealPlans);
        }

        private static void Insert(MigrationBuilder mb, string table, (Guid Id, string Code, string Name)[] rows)
        {
            var values = new object[rows.Length, Columns.Length];
            for (var i = 0; i < rows.Length; i++)
            {
                object[] row = [rows[i].Id, rows[i].Code, rows[i].Name, true, SeededAt, System, SeededAt, System];
                for (var j = 0; j < row.Length; j++) values[i, j] = row[j];
            }
            mb.InsertData(table: table, schema: "nom", columns: Columns, values: values);
        }

        private static void Delete(MigrationBuilder mb, string table, (Guid Id, string Code, string Name)[] rows)
        {
            mb.DeleteData(table: table, schema: "nom", keyColumn: "ID", keyValues: rows.Select(r => (object)r.Id).ToArray());
        }
    }
}
