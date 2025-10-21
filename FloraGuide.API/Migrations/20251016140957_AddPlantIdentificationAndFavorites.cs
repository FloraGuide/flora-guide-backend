using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FloraGuide.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPlantIdentificationAndFavorites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlantIdentifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PlantName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SimilarImages = table.Column<string>(type: "text", nullable: true),
                    ScientificName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Probability = table.Column<double>(type: "numeric(5,2)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CareTips = table.Column<string>(type: "text", nullable: true),
                    MinTemp = table.Column<double>(type: "double precision", nullable: true),
                    MaxTemp = table.Column<double>(type: "double precision", nullable: true),
                    MinLightLux = table.Column<double>(type: "double precision", nullable: true),
                    MaxLightLux = table.Column<double>(type: "double precision", nullable: true),
                    MinEnvHumid = table.Column<double>(type: "double precision", nullable: true),
                    MaxEnvHumid = table.Column<double>(type: "double precision", nullable: true),
                    MinSoilMoist = table.Column<double>(type: "double precision", nullable: true),
                    MaxSoilMoist = table.Column<double>(type: "double precision", nullable: true),
                    AdditionalInfo = table.Column<string>(type: "text", nullable: true),
                    IdentifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantIdentifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlantIdentifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PlantIdentificationId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_PlantIdentifications_PlantIdentificationId",
                        column: x => x.PlantIdentificationId,
                        principalTable: "PlantIdentifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_favorites_user",
                table: "Favorites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_PlantIdentificationId",
                table: "Favorites",
                column: "PlantIdentificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId_PlantIdentificationId",
                table: "Favorites",
                columns: new[] { "UserId", "PlantIdentificationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_plantident_date",
                table: "PlantIdentifications",
                column: "IdentifiedAt");

            migrationBuilder.CreateIndex(
                name: "idx_plantident_name",
                table: "PlantIdentifications",
                column: "PlantName");

            migrationBuilder.CreateIndex(
                name: "idx_plantident_user",
                table: "PlantIdentifications",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "PlantIdentifications");
        }
    }
}
