using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudDyMeal.Migrations;

public partial class _20261212151859_RepairMissingTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Stalls",
            columns: table => new
            {
                StallId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StallNumber = table.Column<int>(type: "int", nullable: false),
                DisplayCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsOpen = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Stalls", x => x.StallId);
            });

        migrationBuilder.CreateTable(
            name: "AddOns",
            columns: table => new
            {
                AddOnId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StallId = table.Column<int>(type: "int", nullable: false),
                AppliesTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsAvailable = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AddOns", x => x.AddOnId);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AddOns");
        migrationBuilder.DropTable(name: "Stalls");
    }
}