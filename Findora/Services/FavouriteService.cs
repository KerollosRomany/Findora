using Findora.Data;
using Findora.Models;
using Findora.Services.Interfaces;
using Findora.ViewModels.Places;
using Microsoft.EntityFrameworkCore;

namespace Findora.Services
{
    public class FavouriteService : IFavouriteService
    {
        private readonly AppDbContext _context;
        private readonly IPlaceService _placeService;

        public FavouriteService(AppDbContext appDbContext, IPlaceService placeService)
        {
            _context = appDbContext;
            _placeService = placeService;
        }
        public async Task<List<PlaceCardViewModel>> GetMyFavouritesAsync(string userId)
        {
            var result = _context.Favourites
                .Where(f => f.UserId == userId).Select(f => f.Place);

            return await _placeService.ToCardsAsync(result);

        }

        public async Task<FavouriteResult> ToggleFavouriteAsync(string userId, int placeId)
        {
            var placeExist = await _context.Places.AnyAsync(p => p.Id == placeId);
            if (!placeExist) return FavouriteResult.PlaceNotFound;

            var favourite = await _context.Favourites.FindAsync(userId, placeId);

            if (favourite != null)
            {
                _context.Favourites.Remove(favourite);
                await _context.SaveChangesAsync();
                return FavouriteResult.Removed;
            }
            else
            {
                _context.Favourites.Add(new Favourite
                {
                    PlaceId = placeId,
                    UserId = userId
                });
                await _context.SaveChangesAsync();
                return FavouriteResult.Added;
            }
        }
    }
}
