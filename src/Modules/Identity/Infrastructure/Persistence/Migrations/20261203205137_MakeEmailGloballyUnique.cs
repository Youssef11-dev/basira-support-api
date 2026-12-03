using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basira.Modules.Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeEmailGloballyUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_OrganizationId_Email",
                schema: "identity",
                table: "users");

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                schema: "identity",
                table: "users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_OrganizationId",
                schema: "identity",
                table: "users",
                column: "OrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_Email",
                schema: "identity",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_OrganizationId",
                schema: "identity",
                table: "users");

            migrationBuilder.CreateIndex(
                name: "IX_users_OrganizationId_Email",
                schema: "identity",
                table: "users",
                columns: new[] { "OrganizationId", "Email" },
                unique: true);
        }
    }
}
