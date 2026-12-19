using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudDyMeal.Migrations;

/// <inheritdoc />
public partial class _20261219022348_RemoveUnusedColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "StallId",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "DisplayCode",
            table: "Stalls");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "StallId",
            table: "Users",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DisplayCode",
            table: "Stalls",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }
}
