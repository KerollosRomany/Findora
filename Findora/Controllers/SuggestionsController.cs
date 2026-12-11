using Findora.Data;
using Findora.Services.Interfaces;
using Findora.ViewModels.Common;
using Findora.ViewModels.Places;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Findora.Controllers
{
    [Authorize(Roles = AppRoles.Student)]
    public class SuggestionsController : Controller
    {
        private readonly IPlaceService _placeService;
        private readonly ILocationService _locationService;
        private readonly ISuggestionService _suggestionService;

        public SuggestionsController(IPlaceService placeService, ILocationService locationService, ISuggestionService suggestionService) 
        {
            _placeService = placeService;
            _locationService = locationService;
            _suggestionService = suggestionService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            
            var model = new PlaceSuggestionFormViewModel();
            await LoadDataAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlaceSuggestionFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDataAsync(model);
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _suggestionService.CreateSuggestionAsync(userId, model);

            if (result == SuggestionResult.Success)
            {
                TempData["Success"] = "Your suggestion has been submitted.";
                return RedirectToAction(nameof(Mine));
            }

            var message = result switch
            {
                SuggestionResult.AlreadySuggested => "You have already suggested this place.",
                SuggestionResult.PlaceExists => "This place already exists.",
                SuggestionResult.CityNotFound => "Selected city does not exist.",
                _ => "Something went wrong."
            };

            ModelState.AddModelError(string.Empty, message);
            await LoadDataAsync(model);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Mine()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await _suggestionService.GetMySuggestionsAsync(userId);
            return View(result);
        }


        private async Task LoadDataAsync(PlaceSuggestionFormViewModel model)
        {
            var governorates = await _locationService.GetGovernoratesAsync();
            var amenities = await _placeService.GetAmenitiesAsync();

            model.Governorates = governorates;

            model.Amenities = amenities;

            model.Cities = model.GovernorateId.HasValue
                ? await _locationService.GetCityOptionsAsync(model.GovernorateId.Value)
                : new List<LookupItemViewModel>();
        }
    }
}
