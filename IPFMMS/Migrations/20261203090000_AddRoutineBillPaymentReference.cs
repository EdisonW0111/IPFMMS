using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace IPFMMS.Migrations;
public partial class AddRoutineBillPaymentReference : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "paymentReference",
            table: "RoutineBillPayments",
            type: "varchar(100)",
            maxLength: 100,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "paymentReference",table: "RoutineBillPayments");
    }
}
