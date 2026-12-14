using BarsGR.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261214090000_AddAuthentication")]
    public partial class AddAuthentication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "role", table: "users",
                type: "character varying(40)", maxLength: 40,
                nullable: false, defaultValue: "CreditAnalyst");

            migrationBuilder.AddColumn<string>(
                name: "password_hash", table: "users",
                type: "character varying(500)", maxLength: 500,
                nullable: false, defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE users
                SET login = CASE id WHEN 1 THEN 'dispatcher' WHEN 2 THEN 'engineer' ELSE login END,
                    role = CASE id WHEN 1 THEN 'CreditManager' ELSE 'CreditAnalyst' END
                WHERE id IN (1, 2);
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE users
                SET login = CASE id WHEN 1 THEN 'asmirnov' WHEN 2 THEN 'mivanova' ELSE login END
                WHERE id IN (1, 2);
                """);
            migrationBuilder.DropColumn(name: "password_hash", table: "users");
            migrationBuilder.DropColumn(name: "role", table: "users");
        }
    }
}
