using Findora.Data;
using Findora.Enums;
using Findora.Models;
using Findora.Services.Interfaces;
using Findora.ViewModels.Common;
using Findora.ViewModels.Places;
using Microsoft.EntityFrameworkCore;

namespace Findora.Services
{
    public class SuggestionService : ISuggestionService
    {
        private readonly AppDbContext _context;
        public SuggestionService (AppDbContext context)
        {
            _context = context;
        }
        public async Task<SuggestionResult> CreateSuggestionAsync(string userId, PlaceSuggestionFormViewModel model)
        {
            var cityId = model.CityId!.Value;
            var name = model.Name.Trim();

            if (!await _context.Cities.AnyAsync(c => c.Id == cityId)) return SuggestionResult.CityNotFound;


            var alreadySuggested = await _context.PlaceSuggestions.AnyAsync(s =>
                s.UserId == userId &&
                s.CityId == cityId &&
                s.Name == name &&
                s.Status == PlaceSuggestionStatus.Pending);
            if (alreadySuggested) return SuggestionResult.AlreadySuggested;

            var placeExists = await _context.Places.AnyAsync(p =>
                p.Name == name &&
                p.CityId == cityId);
            if(placeExists) return SuggestionResult.PlaceExists;

            var amenityIds = model.SelectedAmenityIds.Distinct().ToList();

            var suggestion = new PlaceSuggestion
            {
                Name = name,
                Type = model.Type!.Value,
                Address = model.Address.Trim(),
                CityId = cityId,
                UserId = userId,
                PlaceSuggestionAmenities = amenityIds
                    .Select(id => new PlaceSuggestionAmenity { AmenityId = id })
                    .ToList()
            };


            _context.PlaceSuggestions.Add(suggestion);
            await _context.SaveChangesAsync(); 
            return SuggestionResult.Success;
        }

        public async Task<List<PlaceSuggestionViewModel>> GetMySuggestionsAsync(string userId)
        {
            return await _context.PlaceSuggestions
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new PlaceSuggestionViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Type = s.Type,
                    Address = s.Address,
                    CityName = s.City.Name,
                    GovernorateName = s.City.Governorate.Name,
                    CreatedAt = s.CreatedAt,
                    Status = s.Status,
                    PlaceId = s.PlaceId,
                    Amenities = s.PlaceSuggestionAmenities
                        .Select(sa => new LookupItemViewModel
                        {
                            Id = sa.AmenityId,
                            Name = sa.Amenity.Name
                        }).ToList()
                })
                .ToListAsync();
        }
    }
}
