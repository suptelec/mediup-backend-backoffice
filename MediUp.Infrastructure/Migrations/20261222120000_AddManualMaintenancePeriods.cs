using Microsoft.EntityFrameworkCore.Migrations;

namespace MediUp.Infrastructure.Migrations;

public partial class AddManualMaintenancePeriods : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ManualMaintenancePeriods", schema: "mup", table: "ElectriCompany",
            type: "longtext", nullable: true).Annotation("MySql:CharSet", "utf8mb4");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ManualMaintenancePeriods", schema: "mup", table: "ElectriCompany");
    }
}
