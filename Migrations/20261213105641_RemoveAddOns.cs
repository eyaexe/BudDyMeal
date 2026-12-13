using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudDyMeal.Migrations;

/// <inheritdoc />
public partial class _20261213105641_RemoveAddOns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AddOns");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AddOns",
            columns: table => new
            {
                AddOnId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AppliesTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                StallId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AddOns", x => x.AddOnId);
            });
    }
}
