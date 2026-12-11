using Findora.ViewModels.Places;

namespace Findora.Services.Interfaces
{
    public enum SuggestionResult
    {
        Success,
        AlreadySuggested,
        PlaceExists,
        CityNotFound

    }
    public interface ISuggestionService
    {
        Task<SuggestionResult> CreateSuggestionAsync(string userId, PlaceSuggestionFormViewModel model);
        Task<List<PlaceSuggestionViewModel>> GetMySuggestionsAsync(string userId);
    }
}
