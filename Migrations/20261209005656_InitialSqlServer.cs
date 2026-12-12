using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudDyMeal.Migrations;

/// <inheritdoc />
public partial class _20261209005656_InitialSqlServer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FoodItems",
            columns: table => new
            {
                ItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StallId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Size = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FoodItems", x => x.ItemId);
            });

        migrationBuilder.CreateTable(
            name: "SavedCombos",
            columns: table => new
            {
                ComboId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<int>(type: "int", nullable: false),
                ComboName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                TotalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                SelectedItemId = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SavedCombos", x => x.ComboId);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StallId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FoodItems");

        migrationBuilder.DropTable(
            name: "SavedCombos");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
