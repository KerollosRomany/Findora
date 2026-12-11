using Findora.Enums;
using Findora.ViewModels.Common;
using System.ComponentModel.DataAnnotations;

namespace Findora.ViewModels.Places
{
    public class PlaceSuggestionFormViewModel
    {
        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;


        [Required]
        public PlaceType? Type { get; set; }


        [Required, StringLength(300)]
        public string Address { get; set; } = string.Empty;

        public int? GovernorateId { get; set; }  

        [Required]
        public int? CityId { get; set; }

        public List<int> SelectedAmenityIds { get; set; } = new();


        public List<LookupItemViewModel> Governorates { get; set; } = new();
        public List<LookupItemViewModel> Cities { get; set; } = new();
        public List<LookupItemViewModel> Amenities { get; set; } = new();
    }
}
