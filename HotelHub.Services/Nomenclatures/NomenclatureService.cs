using HotelHub.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHub.Services.Nomenclatures {
    public class NomenclatureService(ApplicationDbContext db) : INomenclatureService {
        public async Task<IReadOnlyList<NomenclatureItem>> GetRoomTypesAsync(CancellationToken ct = default) =>
            await db.RoomTypes.AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new NomenclatureItem(x.Id, x.Code, x.Name, x.IsActive))
                .ToListAsync(ct);

        public async Task<IReadOnlyList<NomenclatureItem>> GetMealPlansAsync(CancellationToken ct = default) =>
            await db.MealPlans.AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new NomenclatureItem(x.Id, x.Code, x.Name, x.IsActive))
                .ToListAsync(ct);
    }
}
