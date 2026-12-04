using HotelHub.Services.Hotels;
using HotelHub.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Web.Areas.Admin.Controllers {
    public class HotelsController(IHotelService hotels, IHotelRoomTypeService roomTypes) : AdminController {
        // GET /Admin, /Admin/Hotels
        public async Task<IActionResult> Index(CancellationToken ct) =>
            View(await hotels.GetAllAsync(ct));

        // GET /Admin/Hotels/New: the hotel page with an empty form; the other tabs are locked until it is saved
        [HttpGet]
        public IActionResult New() =>
            View(nameof(Details), new HotelPageModel(new HotelInput(), null, HotelPageModel.General));

        // GET /Admin/Hotels/Details/{id}?tab=rooms
        [HttpGet]
        public async Task<IActionResult> Details(Guid id, string? tab, CancellationToken ct) {
            if (await hotels.GetAsync(id, ct) is not { } hotel) return NotFound();

            var page = new HotelPageModel(hotel, hotel, HotelPageModel.NormalizeTab(tab));
            if (page.Tab == HotelPageModel.Prices)
                page = page with { RoomTypes = await roomTypes.GetAllAsync(id, ct) };

            return View(page);
        }

        // POST from the "Основни данни" form; on success redirects back (refresh does not resend the form)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([Bind(Prefix = nameof(HotelPageModel.Input))] HotelInput input, CancellationToken ct) {
            HotelInput? saved = null;
            if (input.Id is Guid id) {
                saved = await hotels.GetAsync(id, ct);
                if (saved is null) return NotFound();
            }

            // invalid: the same page again, with the user's values and the errors
            if (!ModelState.IsValid)
                return View(nameof(Details), new HotelPageModel(input, saved, HotelPageModel.General));

            var hotelId = await hotels.SaveAsync(input, ct);
            if (hotelId is null) return NotFound();

            TempData["Success"] = saved is null ? "Хотелът е създаден." : "Промените са записани.";
            return RedirectToAction(nameof(Details), new { id = hotelId });
        }
    }
}
