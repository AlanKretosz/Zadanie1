using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zadanie1.Data.Migrations
{
    /// <inheritdoc />
    public partial class RestrictDeleteRoomWithPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocationPoints_Rooms_RoomId",
                table: "LocationPoints");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationPoints_Rooms_RoomId",
                table: "LocationPoints",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocationPoints_Rooms_RoomId",
                table: "LocationPoints");

            migrationBuilder.AddForeignKey(
                name: "FK_LocationPoints_Rooms_RoomId",
                table: "LocationPoints",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
