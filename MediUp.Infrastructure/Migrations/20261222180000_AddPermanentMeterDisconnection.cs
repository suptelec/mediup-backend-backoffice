using Microsoft.EntityFrameworkCore.Migrations;

namespace MediUp.Infrastructure.Migrations;

public partial class AddPermanentMeterDisconnection : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateOnly>("DisconnectedOn", "LigtherMetric", "date", schema: "mup", nullable: true);
        migrationBuilder.AddColumn<string>("DisconnectionReason", "LigtherMetric", "longtext", schema: "mup", nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn("DisconnectedOn", "LigtherMetric", "mup");
        migrationBuilder.DropColumn("DisconnectionReason", "LigtherMetric", "mup");
    }
}
