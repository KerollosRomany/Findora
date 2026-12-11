using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Findora.Migrations
{
    /// <inheritdoc />
    public partial class AddPlaceSuggestionAmenities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlaceSuggestionAmenities",
                columns: table => new
                {
                    PlaceSuggestionId = table.Column<int>(type: "int", nullable: false),
                    AmenityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaceSuggestionAmenities", x => new { x.PlaceSuggestionId, x.AmenityId });
                    table.ForeignKey(
                        name: "FK_PlaceSuggestionAmenities_Amenities_AmenityId",
                        column: x => x.AmenityId,
                        principalTable: "Amenities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlaceSuggestionAmenities_PlaceSuggestions_PlaceSuggestionId",
                        column: x => x.PlaceSuggestionId,
                        principalTable: "PlaceSuggestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlaceSuggestionAmenities_AmenityId",
                table: "PlaceSuggestionAmenities",
                column: "AmenityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlaceSuggestionAmenities");
        }
    }
}
