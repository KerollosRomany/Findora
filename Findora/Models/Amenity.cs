namespace Findora.Models;

public class Amenity
{
    public int Id { get; set; }

    public string Name { get; set; }

    public ICollection<PlaceAmenity> PlaceAmenities { get; set; }
        = new List<PlaceAmenity>();

    public ICollection<PlaceSuggestionAmenity> PlaceSuggestionAmenities { get; set; }
        = new List<PlaceSuggestionAmenity>();
}