using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloraGuide.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProbabilityColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Probability",
                table: "PlantIdentifications");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Probability",
                table: "PlantIdentifications",
                type: "numeric(5,2)",
                nullable: true);
        }
    }
}
