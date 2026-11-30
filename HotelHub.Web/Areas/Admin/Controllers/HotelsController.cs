using HotelHub.Services.Hotels;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Web.Areas.Admin.Controllers {
    public class HotelsController(IHotelService hotels) : AdminController {
        // GET /Admin, /Admin/Hotels
        public async Task<IActionResult> Index(CancellationToken ct) =>
            View(await hotels.GetAllAsync(ct));
    }
}
