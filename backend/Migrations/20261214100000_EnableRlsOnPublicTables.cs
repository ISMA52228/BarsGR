using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    public partial class EnableRlsOnPublicTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    EXECUTE 'REVOKE ALL ON TABLE public.users, public.credit_products, public.credit_risk_requests, public."__EFMigrationsHistory" FROM PUBLIC';
                    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'anon') THEN
                        EXECUTE 'REVOKE ALL ON TABLE public.users, public.credit_products, public.credit_risk_requests, public."__EFMigrationsHistory" FROM anon';
                    END IF;
                    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'authenticated') THEN
                        EXECUTE 'REVOKE ALL ON TABLE public.users, public.credit_products, public.credit_risk_requests, public."__EFMigrationsHistory" FROM authenticated';
                    END IF;
                END $$;

                ALTER TABLE public.users ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public.credit_products ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public.credit_risk_requests ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public."__EFMigrationsHistory" ENABLE ROW LEVEL SECURITY;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep the hardening in place when rolling back application code.
        }
    }
}

