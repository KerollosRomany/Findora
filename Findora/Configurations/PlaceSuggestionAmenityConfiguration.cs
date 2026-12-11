using Findora.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Findora.Configurations
{
    public class PlaceSuggestionAmenityConfiguration : IEntityTypeConfiguration<PlaceSuggestionAmenity>
    {
        public void Configure(EntityTypeBuilder<PlaceSuggestionAmenity> builder)
        {
            builder.HasKey(x => new { x.PlaceSuggestionId, x.AmenityId });

            builder.HasOne(x => x.PlaceSuggestion)
                .WithMany(x => x.PlaceSuggestionAmenities)
                .HasForeignKey(x => x.PlaceSuggestionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Amenity)
                .WithMany(x => x.PlaceSuggestionAmenities)
                .HasForeignKey(x => x.AmenityId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
