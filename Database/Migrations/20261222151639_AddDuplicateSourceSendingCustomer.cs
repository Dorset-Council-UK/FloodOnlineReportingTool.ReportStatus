using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloodOnlineReportingTool.Database.Migrations;

/// <inheritdoc />
public partial class _20261222151639_AddDuplicateSourceSendingCustomer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "SendingCustomer",
            schema: "fortreportstatus",
            table: "FloodReportSourceDuplicates",
            type: "integer",
            nullable: false,
            defaultValue: 2);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SendingCustomer",
            schema: "fortreportstatus",
            table: "FloodReportSourceDuplicates");
    }
}
