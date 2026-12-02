using HotelHub.Services.Nomenclatures;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Web.Areas.Admin.Controllers {
    public class MealPlansController(INomenclatureService nomenclatures) : AdminController {
        // GET /admin/meal-plans
        public async Task<IActionResult> Index(CancellationToken ct) =>
            View(await nomenclatures.GetMealPlansAsync(ct));
    }
}
