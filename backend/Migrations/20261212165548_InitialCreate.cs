using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "credit_products",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_credit_products", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    login = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "credit_risk_requests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    credit_product_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_credit_risk_requests", x => x.id);
                    table.CheckConstraint("ck_credit_risk_requests_description_length", "char_length(description) BETWEEN 10 AND 500");
                    table.CheckConstraint("ck_credit_risk_requests_status", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.CheckConstraint("ck_credit_risk_requests_title_length", "char_length(title) BETWEEN 5 AND 80");
                    table.ForeignKey(
                        name: "FK_credit_risk_requests_credit_products_credit_product_id",
                        column: x => x.credit_product_id,
                        principalTable: "credit_products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_credit_risk_requests_users_assignee_id",
                        column: x => x.assignee_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_credit_risk_requests_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "credit_products",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Потребительский кредит" },
                    { 2, "Автокредит" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "login", "name" },
                values: new object[,]
                {
                    { 1, "asmirnov", "Алексей Смирнов" },
                    { 2, "mivanova", "Мария Иванова" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_credit_products_name",
                table: "credit_products",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "credit_risk_requests_credit_product_id_idx",
                table: "credit_risk_requests",
                column: "credit_product_id");

            migrationBuilder.CreateIndex(
                name: "credit_risk_requests_status_idx",
                table: "credit_risk_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_credit_risk_requests_assignee_id",
                table: "credit_risk_requests",
                column: "assignee_id");

            migrationBuilder.CreateIndex(
                name: "IX_credit_risk_requests_created_by_user_id",
                table: "credit_risk_requests",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_credit_risk_requests_number",
                table: "credit_risk_requests",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_login",
                table: "users",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "credit_risk_requests");

            migrationBuilder.DropTable(
                name: "credit_products");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
