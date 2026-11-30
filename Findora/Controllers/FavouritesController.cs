using Findora.Data;
using Findora.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Findora.Controllers
{
    [Authorize(Roles = AppRoles.Student)]
    public class FavouritesController : Controller
    {
        private readonly IFavouriteService _favouriteService;

        public FavouritesController(IFavouriteService favouriteService) 
        {
            _favouriteService = favouriteService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var favourites = await _favouriteService.GetMyFavouritesAsync(userId);
            return View(favourites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int placeId, string? returnUrl)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _favouriteService.ToggleFavouriteAsync(userId, placeId);

            switch (result)
            {
                case FavouriteResult.Added:
                    TempData["Success"] = "Added to your favourites.";
                    break;
                case FavouriteResult.Removed:
                    TempData["Success"] = "Removed from your favourites.";
                    break;
                case FavouriteResult.PlaceNotFound:
                    return NotFound();
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Details", "Places", new { id = placeId });
        }

    }
}
