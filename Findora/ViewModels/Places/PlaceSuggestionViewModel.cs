using Findora.Enums;
using Findora.ViewModels.Common;

namespace Findora.ViewModels.Places
{
    public class PlaceSuggestionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PlaceType Type { get; set; }
        public string Address { get; set; } = string.Empty;
        public string GovernorateName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public PlaceSuggestionStatus Status { get; set; }
        public List<LookupItemViewModel> Amenities { get; set; } = new();
        public int? PlaceId { get; set; }
    }
}
