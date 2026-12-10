using HotelHub.Services.Hotels;
using HotelHub.Services.Nomenclatures;
using HotelHub.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Web.Areas.Admin.Controllers
{
    public class HotelsController(
        IHotelService hotels,
        IHotelRoomTypeService roomTypes,
        IHotelMealPlanService mealPlans,
        INomenclatureService nom) : AdminController
    {
        // GET /Admin, /Admin/Hotels
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var list = await hotels.GetAllAsync(ct);
            return View(list);
        }

        // GET /Admin/Hotels/New: the hotel page with an empty form; the other tabs are locked until it is saved
        [HttpGet]
        public IActionResult New()
        {
            var page = new HotelPageModel(new HotelInput(), null, HotelPageModel.General);
            return View(nameof(Details), page);
        }

        // GET /Admin/Hotels/Details/{id}?tab=rooms
        // prices/meals tabs: ?add=true opens the empty drawer, ?edit={rowId} opens it with that item
        [HttpGet]
        public async Task<IActionResult> Details(Guid id, string? tab, bool add, Guid? edit, CancellationToken ct)
        {
            var hotel = await hotels.GetAsync(id, ct);
            if (hotel == null) return NotFound();

            var page = new HotelPageModel(hotel, hotel, HotelPageModel.NormalizeTab(tab));
            if (page.Tab == HotelPageModel.Prices)
            {
                page = await WithPricesAsync(page, id, ct);

                if (edit != null)
                {
                    var row = page.HotelRoomTypes.FirstOrDefault(x => x.Id == edit);
                    if (row == null) return NotFound();

                    var input = new HotelRoomTypeInput { Id = row.Id, RoomTypeId = row.RoomTypeId, PricePerNight = row.PricePerNight, IsActive = row.IsActive };
                    page = page with { PriceInput = input, PriceDrawerOpen = true };
                }
                else if (add)
                {
                    page = page with { PriceDrawerOpen = true };
                }
            }
            else if (page.Tab == HotelPageModel.Meals)
            {
                page = await WithMealsAsync(page, id, ct);

                if (edit != null)
                {
                    var row = page.HotelMealPlans.FirstOrDefault(x => x.Id == edit);
                    if (row == null) return NotFound();

                    var input = new HotelMealPlanInput
                    {
                        Id = row.Id,
                        MealPlanId = row.MealPlanId,
                        AdultPrice = row.AdultPrice,
                        ChildPrice = row.ChildPrice
                    };
                    page = page with { MealInput = input, MealDrawerOpen = true };
                }
                else if (add)
                {
                    page = page with { MealDrawerOpen = true };
                }
            }

            return View(page);
        }

        // POST from the "Основни данни" form; on success redirects back (refresh does not resend the form)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([Bind(Prefix = "Input")] HotelInput input, CancellationToken ct)
        {
            // editing: the hotel must exist; a new hotel has no Id yet
            HotelInput? saved = null;
            if (input.Id != null)
            {
                saved = await hotels.GetAsync(input.Id.Value, ct);
                if (saved == null) return NotFound();
            }

            // invalid: the same page again, with the user's values and the errors
            if (!ModelState.IsValid)
            {
                var page = new HotelPageModel(input, saved, HotelPageModel.General);
                return View(nameof(Details), page);
            }

            var hotelId = await hotels.SaveAsync(input, ct);
            if (hotelId == null) return NotFound();

            if (saved == null)
                TempData["Success"] = "Хотелът е създаден.";
            else
                TempData["Success"] = "Промените са записани.";

            return RedirectToAction(nameof(Details), new { id = hotelId });
        }

        // POST from the drawer in "Цени на стаи": adds a room type with its price or changes the price of an added one
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePrice(Guid id, [Bind(Prefix = "PriceInput")] HotelRoomTypeInput input, CancellationToken ct)
        {
            var hotel = await hotels.GetAsync(id, ct);
            if (hotel == null) return NotFound();

            if (ModelState.IsValid)
            {
                var error = await roomTypes.SaveAsync(id, input, ct);
                if (error == null)
                {
                    TempData["Success"] = "Цената е записана.";
                    return RedirectToAction(nameof(Details), new { id, tab = HotelPageModel.Prices });
                }

                // an error from the service (e.g. inactive type) is shown under the room type field
                ModelState.AddModelError("PriceInput.RoomTypeId", error);
            }

            // errors: the tab again, with the user's values; the drawer opens by itself
            var page = new HotelPageModel(hotel, hotel, HotelPageModel.Prices) { PriceInput = input, PriceDrawerOpen = true };
            page = await WithPricesAsync(page, id, ct);
            return View(nameof(Details), page);
        }

        // POST from the "Премахни" button in the prices drawer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePrice(Guid id, Guid priceId, CancellationToken ct)
        {
            var error = await roomTypes.DeleteAsync(id, priceId, ct);
            if (error == null)
                TempData["Success"] = "Типът е премахнат.";
            else
                TempData["Error"] = error;

            return RedirectToAction(nameof(Details), new { id, tab = HotelPageModel.Prices });
        }

        // POST from the drawer in "Изхранване": adds a meal plan with prices or changes the prices of an added one
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveMeal(Guid id, [Bind(Prefix = "MealInput")] HotelMealPlanInput input, CancellationToken ct)
        {
            var hotel = await hotels.GetAsync(id, ct);
            if (hotel == null) return NotFound();

            if (ModelState.IsValid)
            {
                var error = await mealPlans.SaveAsync(id, input, ct);
                if (error == null)
                {
                    TempData["Success"] = "Изхранването е записано.";
                    return RedirectToAction(nameof(Details), new { id, tab = HotelPageModel.Meals });
                }

                // an error from the service (e.g. inactive or duplicate plan) is shown under the meal plan field
                ModelState.AddModelError("MealInput.MealPlanId", error);
            }

            // errors: the tab again, with the user's values; the drawer opens by itself
            var page = new HotelPageModel(hotel, hotel, HotelPageModel.Meals) { MealInput = input, MealDrawerOpen = true };
            page = await WithMealsAsync(page, id, ct);
            return View(nameof(Details), page);
        }

        // POST from the "Премахни" button in the meals drawer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMeal(Guid id, Guid mealId, CancellationToken ct)
        {
            var error = await mealPlans.DeleteAsync(id, mealId, ct);
            if (error == null)
                TempData["Success"] = "Изхранването е премахнато.";
            else
                TempData["Error"] = error;

            return RedirectToAction(nameof(Details), new { id, tab = HotelPageModel.Meals });
        }

        // loads what the "Цени на стаи" tab shows; "with" makes a copy of the page with these filled in
        private async Task<HotelPageModel> WithPricesAsync(HotelPageModel page, Guid id, CancellationToken ct)
        {
            var prices = await roomTypes.GetAllAsync(id, ct);
            var options = await nom.GetRoomTypesAsync(ct);
            return page with { HotelRoomTypes = prices, RoomTypesOptions = options };
        }

        // loads what the "Изхранване" tab shows
        private async Task<HotelPageModel> WithMealsAsync(HotelPageModel page, Guid id, CancellationToken ct)
        {
            var meals = await mealPlans.GetAllAsync(id, ct);
            var options = await nom.GetMealPlansAsync(ct);
            return page with { HotelMealPlans = meals, MealPlansOptions = options };
        }
    }
}