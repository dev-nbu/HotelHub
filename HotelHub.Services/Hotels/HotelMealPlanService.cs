using HotelHub.Data;
using HotelHub.Data.Models.Hotels;
using Microsoft.EntityFrameworkCore;

namespace HotelHub.Services.Hotels
{
    public class HotelMealPlanService(ApplicationDbContext db) : IHotelMealPlanService
    {
        public async Task<IReadOnlyList<HotelMealPlanItem>> GetAllAsync(Guid hotelId, CancellationToken ct = default)
        {
            return await db.HotelMealPlans.AsNoTracking()
                .Where(hmp => hmp.HotelId == hotelId)
                .OrderBy(hmp => hmp.MealPlan.Code)
                .Select(hmp => new HotelMealPlanItem(
                    hmp.Id,
                    hmp.HotelId,
                    hmp.MealPlanId,
                    hmp.MealPlan.Code,
                    hmp.MealPlan.Name,
                    hmp.AdultPrice,
                    hmp.ChildPrice,
                    db.Reservations.Count(r => r.HotelId == hmp.HotelId && r.HotelMealPlanId == hmp.Id)
                ))
                .ToListAsync(ct);
        }

        public async Task<string?> SaveAsync(Guid hotelId, HotelMealPlanInput input, CancellationToken ct = default)
        {
            if (input.MealPlanId is not Guid mealPlanId
                || input.AdultPrice is not decimal adultPrice
                || input.ChildPrice is not decimal childPrice)
                return "Попълни плана и цените.";

            // edit: only the prices of an existing row change
            if (input.Id != null)
            {
                var row = await db.HotelMealPlans.FirstOrDefaultAsync(x => x.Id == input.Id && x.HotelId == hotelId, ct);
                if (row == null) return "Планът за изхранване не е намерен.";

                row.AdultPrice = adultPrice;
                row.ChildPrice = childPrice;
                await db.SaveChangesAsync(ct);
                return null;
            }

            // add: the dropdown disables inactive plans, but the form can still be sent with any id
            var mealPlan = await db.MealPlans.AsNoTracking().FirstOrDefaultAsync(m => m.Id == mealPlanId, ct);
            if (mealPlan is null) return "Непознат план за изхранване.";
            if (!mealPlan.IsActive) return "Планът за изхранване е неактивен.";

            // one row per hotel and meal plan; the dropdown disables added ones, checked again here
            if (await db.HotelMealPlans.AnyAsync(x => x.HotelId == hotelId && x.MealPlanId == mealPlanId, ct))
                return "Този план вече е добавен.";

            db.HotelMealPlans.Add(new HotelMealPlan
            {
                HotelId = hotelId,
                MealPlanId = mealPlanId,
                AdultPrice = adultPrice,
                ChildPrice = childPrice
            });

            await db.SaveChangesAsync(ct);
            return null;
        }

        public async Task<string?> DeleteAsync(Guid hotelId, Guid id, CancellationToken ct = default)
        {
            var row = await db.HotelMealPlans.FirstOrDefaultAsync(x => x.Id == id && x.HotelId == hotelId, ct);
            if (row == null) return "Планът за изхранване не е намерен.";

            // reservations point to (hotel, hotelMealPlan) with Restrict
            if (await db.Reservations.AnyAsync(r => r.HotelId == hotelId && r.HotelMealPlanId == id, ct))
                return "Има резервации с този план за изхранване. Не може да бъде премахнат.";

            db.HotelMealPlans.Remove(row);
            await db.SaveChangesAsync(ct);
            return null;
        }
    }
}