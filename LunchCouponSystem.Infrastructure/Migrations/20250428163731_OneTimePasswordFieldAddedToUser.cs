using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunchCouponSystem.Infrastructure.Migrations
{
    public partial class OneTimePasswordFieldAddedToUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OneTimePassword",
                table: "Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OneTimePassword",
                table: "Users");
        }
    }
}
