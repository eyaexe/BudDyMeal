using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudDyMeal.Migrations;

/// <inheritdoc />
public partial class _20261205164745_UpdateSavedCombo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SavedCombos",
            columns: table => new
            {
                ComboId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<int>(type: "INTEGER", nullable: false),
                ComboName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                TotalCost = table.Column<decimal>(type: "TEXT", nullable: false),
                SelectedItemId = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SavedCombos", x => x.ComboId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SavedCombos");
    }
}
