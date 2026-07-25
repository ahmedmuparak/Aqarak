using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aqarak.Migrations
{
    /// <inheritdoc />
    public partial class chat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_PropertyId",
                table: "Conversations");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_PropertyId_CustomerId_OwnerId",
                table: "Conversations",
                columns: new[] { "PropertyId", "CustomerId", "OwnerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_PropertyId_CustomerId_OwnerId",
                table: "Conversations");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_PropertyId",
                table: "Conversations",
                column: "PropertyId");
        }
    }
}
