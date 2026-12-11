namespace Findora.Models
{
    public class PlaceSuggestionAmenity
    {
        public int PlaceSuggestionId { get; set; }
        public PlaceSuggestion PlaceSuggestion { get; set; }

        public int AmenityId { get; set; }
        public Amenity Amenity { get; set; }
    }
}
