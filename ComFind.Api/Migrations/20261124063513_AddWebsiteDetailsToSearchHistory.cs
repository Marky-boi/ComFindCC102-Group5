using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComFind.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddWebsiteDetailsToSearchHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WebsiteTitle",
                table: "SearchHistories",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WebsiteUrl",
                table: "SearchHistories",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WebsiteTitle",
                table: "SearchHistories");

            migrationBuilder.DropColumn(
                name: "WebsiteUrl",
                table: "SearchHistories");
        }
    }
}
