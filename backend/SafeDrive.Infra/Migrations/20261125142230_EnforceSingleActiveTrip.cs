using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SafeDrive.Infra.Migrations
{
    /// <inheritdoc />
    public partial class EnforceSingleActiveTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Trips_DriverId_InProgress",
                table: "Trips",
                column: "DriverId",
                unique: true,
                filter: "\"Status\" = 'InProgress'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Trips_DriverId_InProgress",
                table: "Trips");
        }
    }
}
