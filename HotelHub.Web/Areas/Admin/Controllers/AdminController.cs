using HotelHub.Data.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelHub.Web.Areas.Admin.Controllers {    
    [Area("Admin")]
    [Authorize(Roles = Roles.Admin)]
    public abstract class AdminController : Controller { }
}
