using Findora.ViewModels.Places;

namespace Findora.Services.Interfaces
{
    public enum FavouriteResult
    {
        Added,
        Removed,
        PlaceNotFound
    }
    public interface IFavouriteService
    {
        Task<FavouriteResult> ToggleFavouriteAsync(string userId, int placeId);
        Task<List<PlaceCardViewModel>> GetMyFavouritesAsync(string userId);
    }
}
