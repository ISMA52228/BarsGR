using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <summary>
    /// Защищает таблицы exposed public schema от прямого доступа через Data API.
    /// Приложение обращается к БД через серверную роль postgres с BYPASSRLS.
    /// </summary>
    public partial class EnableRlsOnPublicTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                REVOKE ALL ON TABLE
                    public.users,
                    public.credit_products,
                    public.credit_risk_requests,
                    public."__EFMigrationsHistory"
                FROM PUBLIC, anon, authenticated;

                ALTER TABLE public.users ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public.credit_products ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public.credit_risk_requests ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public."__EFMigrationsHistory" ENABLE ROW LEVEL SECURITY;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Намеренно оставляем RLS включённым при rollback:
            // снятие защиты снова открыло бы таблицы через Data API.
        }
    }
}