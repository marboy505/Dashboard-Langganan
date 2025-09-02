using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SubscriptionDashboard.API.Migrations
{
    public partial class SeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Subscriptions",
                columns: new[] { "Id", "Category", "CompanyName", "EndDate", "IsActive", "Price", "ServiceName", "StartDate" },
                values: new object[,]
                {
                    { 1, "Productivity", "Microsoft", new DateTime(2024, 6, 1, 0, 0, 0, 0), true, 99.99m, "Office 365", new DateTime(2023, 12, 1, 0, 0, 0, 0) },
                    { 2, "Cloud", "Amazon", new DateTime(2024, 3, 1, 0, 0, 0, 0), true, 299.99m, "AWS", new DateTime(2023, 3, 1, 0, 0, 0, 0) },
                    { 3, "Productivity", "Google", new DateTime(2023, 11, 1, 0, 0, 0, 0), false, 49.99m, "G Suite", new DateTime(2023, 8, 1, 0, 0, 0, 0) },
                    { 4, "Communication", "Slack", new DateTime(2024, 4, 1, 0, 0, 0, 0), true, 79.99m, "Team Collaboration", new DateTime(2023, 12, 1, 0, 0, 0, 0) },
                    { 5, "Design", "Adobe", new DateTime(2024, 2, 15, 0, 0, 0, 0), true, 149.99m, "Creative Cloud", new DateTime(2023, 6, 15, 0, 0, 0, 0) }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Subscriptions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Subscriptions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Subscriptions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Subscriptions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Subscriptions",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}