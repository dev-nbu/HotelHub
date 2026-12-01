using HotelHub.Services.Nomenclatures;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Web.Areas.Admin.Controllers {
    public class RoomTypesController(INomenclatureService nomenclatures) : AdminController {
        // GET /Admin/RoomTypes
        public async Task<IActionResult> Index(CancellationToken ct) =>
            View(await nomenclatures.GetRoomTypesAsync(ct));
    }
}
