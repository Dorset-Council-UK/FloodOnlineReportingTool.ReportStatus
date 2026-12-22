using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloodOnlineReportingTool.Database.Migrations;

/// <inheritdoc />
public partial class _20261222150321_AddCustomerColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "SendingCustomer",
            schema: "fortreportstatus",
            table: "FloodReportSources",
            type: "integer",
            nullable: false,
            defaultValue: 2);

        migrationBuilder.AddColumn<int>(
            name: "ResponsibleCustomers",
            schema: "fortreportstatus",
            table: "FloodReports",
            type: "integer",
            nullable: false,
            defaultValue: 2);

        migrationBuilder.AddColumn<int>(
            name: "SendingCustomer",
            schema: "fortreportstatus",
            table: "FloodEvents",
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
            table: "FloodReportSources");

        migrationBuilder.DropColumn(
            name: "ResponsibleCustomers",
            schema: "fortreportstatus",
            table: "FloodReports");

        migrationBuilder.DropColumn(
            name: "SendingCustomer",
            schema: "fortreportstatus",
            table: "FloodEvents");
    }
}
